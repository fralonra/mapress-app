use std::sync::Arc;

use parking_lot::RwLock;

use crate::{palette::Palette, symbol_set::SymbolSet};

#[derive(uniffi::Object)]
pub struct Resources {
    pub inner: Arc<RwLock<mapress_resources::Resources>>,
}

#[uniffi::export]
impl Resources {
    #[uniffi::constructor]
    fn new() -> Self {
        Resources::from(mapress_resources::Resources::default())
    }

    fn add_palette(&self, palette: &Palette) {
        self.inner.write().add_palette(palette.inner.clone());
    }

    fn add_symbol_set(&self, symbol_set: &SymbolSet) {
        self.inner.write().add_symbol_set(symbol_set.inner.clone());
    }
}

impl From<mapress_resources::Resources> for Resources {
    fn from(value: mapress_resources::Resources) -> Self {
        Resources {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
