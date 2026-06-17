use std::sync::Arc;

use parking_lot::RwLock;

use crate::{CoreResources, Palette, Resources, SymbolSet};

#[uniffi::export]
impl Resources {
    fn add_palette(&self, palette: &Palette) {
        self.inner.write().add_palette(palette.inner.read().clone());
    }

    fn add_symbol_set(&self, symbol_set: &SymbolSet) {
        self.inner
            .write()
            .add_symbol_set(symbol_set.inner.read().clone());
    }
}

impl From<CoreResources> for Resources {
    fn from(value: CoreResources) -> Self {
        Resources {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
