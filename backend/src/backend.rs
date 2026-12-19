use std::{fs::File, pin::Pin, sync::Arc};

use image::{
    ImageBuffer, Rgba,
    codecs::png::{CompressionType, FilterType, PngEncoder},
};
use mapress_backend_skia::{BackendTrait, SkiaBackend};
use mapress_cartographer::cartographer::Cartographer;
use mapress_core::{primitives, vector::mark::MarkId};
use parking_lot::RwLock;

use crate::{
    VecRaw, document::Document, errors::Error, hit_test::HitTestResult, primitive::Rect,
    project::Project, resources::Resources,
};

type PinedU8Slice = Pin<Box<[u8]>>;

#[derive(uniffi::Object)]
struct RustBackend {
    inner: Arc<RwLock<Cartographer<SkiaBackend>>>,
    buffer_cache: Arc<RwLock<Option<PinedU8Slice>>>,
}

#[uniffi::export]
impl RustBackend {
    #[uniffi::constructor]
    fn new(width: i32, height: i32) -> Self {
        let backend = SkiaBackend::new(width, height);
        let inner = Cartographer::new(backend);
        let inner = Arc::new(RwLock::new(inner));

        let buffer_cache = Arc::new(RwLock::new(None));

        RustBackend {
            inner,
            buffer_cache,
        }
    }

    fn export_document_to_png(
        &self,
        project: &Project,
        doc: &Document,
        resource: &Resources,
        viewport: Rect,
        path: String,
    ) -> Result<(), Error> {
        self.layout_document(project, doc, resource);
        self.render();

        let Some(buffer) = self.inner.read().backend().snapshot(Some(viewport.into())) else {
            return Err(Error::Image("No underlying pixels read".to_string()));
        };

        let document = doc.inner.read();
        let Some::<ImageBuffer<Rgba<u8>, Vec<u8>>>(buffer) =
            ImageBuffer::from_vec(document.size.0 as u32, document.size.1 as u32, buffer)
        else {
            return Err(Error::Image("Image buffer is not big enough".to_string()));
        };

        let file = File::create(path)?;
        // TODO: compression type
        let encoder =
            PngEncoder::new_with_quality(file, CompressionType::Best, FilterType::default());

        buffer.write_with_encoder(encoder)?;

        Ok(())
    }

    fn get_bounding_box(&self, mark_id: MarkId) -> Rect {
        Rect::from(self.inner.read().bounding_box([mark_id]))
    }

    fn get_bounding_box_many(&self, mark_ids: Vec<MarkId>) -> Rect {
        Rect::from(self.inner.read().bounding_box(mark_ids))
    }

    fn hit_test(&self, x: f64, y: f64, tolerance: f64) -> Option<HitTestResult> {
        self.inner
            .read()
            .hit_test(primitives::Point::new(x, y), tolerance)
            .map(HitTestResult::from)
    }

    fn hit_test_many(&self, x1: f64, y1: f64, x2: f64, y2: f64) -> Vec<HitTestResult> {
        self.inner
            .read()
            .hit_test_many(primitives::Rect::new(
                primitives::Point::new(x1, y1),
                primitives::Point::new(x2, y2),
            ))
            .into_iter()
            .map(HitTestResult::from)
            .collect::<Vec<HitTestResult>>()
    }

    fn layout_document(&self, project: &Project, doc: &Document, resource: &Resources) {
        self.inner.write().layout(
            &doc.inner.read(),
            &project.resource.read(),
            &resource.inner.read(),
        );
    }

    fn render(&self) {
        self.inner.write().render();
    }

    fn resize(&self, width: i32, height: i32) {
        self.inner.write().resize(width, height);
    }

    fn scale(&self, scale: f64) {
        self.inner.read().backend().scale(scale);
    }

    fn set_pivot(&self, x: f64, y: f64) {
        self.inner.read().backend().set_pivot(x, y);
    }

    fn snapshot(&self, viewport: Rect) -> Option<VecRaw> {
        let w = viewport.width as u32;
        let h = viewport.height as u32;
        let buffer = self.inner.read().backend().snapshot(Some(viewport.into()));

        if let Some(buffer) = buffer.clone() {
            image::save_buffer("out.png", &buffer, w, h, image::ColorType::Rgba8);
        }

        let buffer = buffer.map(|buffer| Box::into_pin(buffer.into_boxed_slice()));

        *self.buffer_cache.write() = buffer;

        self.buffer_cache.read().as_ref().map(|data| VecRaw {
            addr: data.as_ptr() as u64,
            len: data.len() as u64,
        })
    }

    fn translate(&self, x: f64, y: f64) {
        self.inner.read().backend().translate(x, y);
    }
}
