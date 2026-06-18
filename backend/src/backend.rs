use mapress_backend_skia::BackendTrait;

use crate::{Document, Resources, RustBackend};

#[uniffi::export]
impl RustBackend {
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
