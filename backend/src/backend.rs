use mapress_backend_skia::BackendTrait;

use crate::{CoreDocument, Document, Resources, RustBackend};

#[uniffi::export]
impl RustBackend {
    fn render_document(&self, doc: &Document, resource: &Resources) {
        let mut catrographer = self.inner.write();

        catrographer.backend().clear();

        unsafe {
            let ptr = doc.inner as *mut CoreDocument;
            catrographer.draw(&(*ptr), &resource.inner.read());
        }
        catrographer.render();
    }

    fn snapshot(&self) -> Option<Vec<u8>> {
        self.inner.read().backend().snapshot(None)
    }

    fn test(&self) {
        self.inner.read().backend().test();
    }
}
