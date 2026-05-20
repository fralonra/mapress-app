use mapress_backend_skia::BackendTrait;
use mapress_core::vector::symbol::SymbolCollection;

use crate::{Document, RustBackend};

#[uniffi::export]
impl RustBackend {
    fn render_document(&self, doc: &Document) {
        let mut catrographer = self.inner.write();

        catrographer.draw(&doc.inner.read(), &SymbolCollection::default());
        catrographer.render();
    }

    fn snapshot(&self) -> Option<Vec<u8>> {
        self.inner.read().backend().snapshot(None)
    }

    fn test(&self) {
        self.inner.read().backend().test();
    }
}
