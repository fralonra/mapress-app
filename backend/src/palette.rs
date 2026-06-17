use std::sync::Arc;

use mapress_mpp::write_to_file;
use mapress_raster::{gradient::Gradient, palette::PaletteStopPattern};
use parking_lot::RwLock;

use crate::{
    Color, CorePalette, CorePaletteStop, Palette, PaletteStop, errors::Error,
    gradient::GradientFormula,
};

#[uniffi::export]
impl Palette {
    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_stops(&self) -> Vec<Arc<PaletteStop>> {
        self.inner
            .read()
            .stops
            .iter()
            .map(|stop| Arc::new(PaletteStop::from(stop.clone())))
            .collect::<Vec<Arc<PaletteStop>>>()
    }

    fn new_stop_color(&self, max: f64, color: Color, border: Option<Color>) {
        let stop = CorePaletteStop {
            max,
            pattern: PaletteStopPattern::Color(color.into()),
            border: border.map(|border| border.into()),
        };
        self.inner.write().add_stop(stop);
    }

    fn new_stop_gradient(
        &self,
        max: f64,
        min: f64,
        from: Color,
        to: Color,
        formula: GradientFormula,
        border: Option<Color>,
    ) {
        let stop = CorePaletteStop {
            max,
            pattern: PaletteStopPattern::Gradient(Gradient {
                max,
                min,
                from: from.into(),
                to: to.into(),
                formula: formula.into(),
            }),
            border: border.map(|border| border.into()),
        };
        self.inner.write().add_stop(stop);
    }

    fn remove_stop(&self, stop: &PaletteStop) {
        self.inner.write().remove_stop(&stop.inner.read());
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_file(&*self.inner.read(), &path).map_err(|err| Error::from(err))
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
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
    fn get_border(&self) -> Option<Color> {
        self.inner.read().border.map(|border| border.into())
    }

    fn get_color(&self) -> Option<Color> {
        let PaletteStopPattern::Color(color) = self.inner.read().pattern else {
            return None;
        };

        Some(Color::from(color))
    }

    fn get_max(&self) -> f64 {
        self.inner.read().max
    }

    fn set_border(&self, border: Option<Color>) {
        self.inner.write().border = border.map(|border| border.into());
    }

    fn set_color(&self, color: Color) {
        let PaletteStopPattern::Color(c) = &mut self.inner.write().pattern else {
            return;
        };

        *c = color.into();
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
