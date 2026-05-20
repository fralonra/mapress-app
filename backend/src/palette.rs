use std::sync::Arc;

use parking_lot::RwLock;

use crate::{Color, CorePalette, CorePaletteStop, Palette, PaletteStop};

#[uniffi::export]
impl Palette {
    fn get_stops(&self) -> Vec<Arc<PaletteStop>> {
        self.inner
            .read()
            .stops
            .iter()
            .map(|stop| Arc::new(PaletteStop::from(stop.clone())))
            .collect::<Vec<Arc<PaletteStop>>>()
    }

    fn new_stop(&self, max: f64, color: Color, border: Option<Color>) {
        let stop = CorePaletteStop {
            max,
            color: color.into(),
            border: border.map(|border| border.into()),
        };
        self.inner.write().add_stop(stop);
    }

    fn remove_stop(&self, stop: &PaletteStop) {
        self.inner.write().remove_stop(&stop.inner.read());
    }
}

impl From<CorePalette> for Palette {
    fn from(value: CorePalette) -> Self {
        Palette {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}

#[uniffi::export]
impl PaletteStop {
    fn get_max(&self) -> f64 {
        self.inner.read().max
    }

    fn set_border(&self, border: Option<Color>) {
        self.inner.write().border = border.map(|border| border.into());
    }

    fn set_color(&self, color: Color) {
        self.inner.write().color = color.into();
    }

    fn set_max(&self, max: f64) {
        self.inner.write().max = max;
    }
}

impl From<CorePaletteStop> for PaletteStop {
    fn from(value: CorePaletteStop) -> Self {
        PaletteStop {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
