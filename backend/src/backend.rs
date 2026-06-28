use std::sync::Arc;

use mapress_backend_skia::{BackendTrait, SkiaBackend};
use mapress_cartographer::cartographer::Cartographer;
use parking_lot::RwLock;

use crate::{document::Document, resources::Resources};

#[derive(uniffi::Object)]
struct RustBackend {
    inner: Arc<RwLock<Cartographer<SkiaBackend>>>,
}

#[uniffi::export]
impl RustBackend {
    #[uniffi::constructor]
    fn new(width: i32, height: i32) -> Self {
        let backend = SkiaBackend::new(width, height);
        let inner = Cartographer::new(backend);
        let inner = Arc::new(RwLock::new(inner));

        RustBackend { inner }
    }

    fn render_document(&self, doc: &Document, resource: &Resources) {
        let mut catrographer = self.inner.write();

        catrographer.backend().clear();

        catrographer.draw(&doc.inner.read(), &resource.inner.read());
        catrographer.render();
    }

    fn snapshot(&self) -> Option<Vec<u8>> {
        self.inner.read().backend().snapshot(None)
    }

    fn test(&self) {
        self.inner.read().backend().test();
    }
}
