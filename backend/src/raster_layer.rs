use std::sync::Arc;

use parking_lot::RwLock;

use crate::{CoreRasterLayer, Palette, RasterLayer};

#[uniffi::export]
impl RasterLayer {
    fn get_palette(&self) -> Arc<Palette> {
        Arc::new(Palette::from(self.inner.read().palette.clone()))
    }

    fn set_palette(&self, palette: Arc<Palette>) {
        self.inner.write().palette = palette.inner.read().clone();
    }
}

impl From<CoreRasterLayer> for RasterLayer {
    fn from(value: CoreRasterLayer) -> Self {
        RasterLayer {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
