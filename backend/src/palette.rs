use std::sync::Arc;

use mapress_core::raster::{
    gradient::Gradient,
    palette::{self, PaletteStopPattern},
};
use parking_lot::RwLock;

use crate::{
    color::Color,
    errors::Error,
    gradient::GradientFormula,
    io::{read_from_yaml, write_to_yaml},
};

#[derive(uniffi::Object)]
pub struct Palette {
    pub inner: Arc<RwLock<palette::Palette>>,
}

#[uniffi::export]
impl Palette {
    #[uniffi::constructor]
    fn new() -> Self {
        Palette::from(palette::Palette::default())
    }

    fn add_stop_color(&self, max: f64, color: Color, border: Option<Color>) {
        let stop = palette::PaletteStop {
            max,
            pattern: PaletteStopPattern::Color(color.into()),
            border: border.map(|border| border.into()),
        };
        self.inner.write().add_stop(stop);
    }

    fn add_stop_gradient(
        &self,
        max: f64,
        min: f64,
        from: Color,
        to: Color,
        formula: GradientFormula,
        border: Option<Color>,
    ) {
        let stop = palette::PaletteStop {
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

    fn clear_stops(&self) {
        self.inner.write().stops.clear();
    }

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

    fn remove_stop(&self, stop: &PaletteStop) {
        self.inner.write().remove_stop(&stop.inner);
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_yaml(&*self.inner.read(), &path).map_err(|err| Error::from(err))
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }
}

impl From<palette::Palette> for Palette {
    fn from(value: palette::Palette) -> Self {
        Palette::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<palette::Palette>>> for Palette {
    fn from(value: Arc<RwLock<palette::Palette>>) -> Self {
        Palette { inner: value }
    }
}

#[derive(uniffi::Object)]
struct PaletteStop {
    inner: Arc<palette::PaletteStop>,
}

#[uniffi::export]
impl PaletteStop {
    fn get_border(&self) -> Option<Color> {
        self.inner.border.map(|border| border.into())
    }

    fn get_color(&self) -> Result<Color, Error> {
        let PaletteStopPattern::Color(color) = self.inner.pattern else {
            return Err(Error::UnmatchedPatternType);
        };

        Ok(Color::from(color))
    }

    fn get_max(&self) -> f64 {
        self.inner.max
    }
}

impl From<Arc<palette::PaletteStop>> for PaletteStop {
    fn from(value: Arc<palette::PaletteStop>) -> Self {
        PaletteStop { inner: value }
    }
}

#[uniffi::export]
fn load_palette(path: String) -> Result<Palette, Error> {
    match read_from_yaml::<_, palette::Palette>(&path) {
        Ok(data) => Ok(Palette::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}
