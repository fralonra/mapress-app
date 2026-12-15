use std::sync::Arc;

use mapress_core::raster::palette;
use parking_lot::RwLock;

use crate::{
    color::Color,
    errors::Error,
    io::{read_from_yaml, write_to_yaml},
};

#[derive(uniffi::Enum)]
pub enum Band {
    Color(Color),
}

impl From<&palette::Band> for Band {
    fn from(value: &palette::Band) -> Self {
        match value {
            palette::Band::Color(color) => Band::Color(Color::from(color)),
        }
    }
}

#[derive(uniffi::Record)]
pub struct IsoLine {
    value: f64,
    stroke: Option<Color>,
}

impl From<&palette::IsoLine> for IsoLine {
    fn from(value: &palette::IsoLine) -> Self {
        IsoLine {
            value: value.value,
            stroke: value.stroke.map(Color::from),
        }
    }
}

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

    fn add_iso_line(&self, value: f64, stroke: Option<Color>) -> u64 {
        self.inner
            .write()
            .add_iso(value, stroke.map(|stroke| stroke.into())) as u64
    }

    fn clear(&self) {
        self.inner.write().clear_isos();
    }

    fn get_bands(&self) -> Vec<Band> {
        self.inner
            .read()
            .get_bands()
            .map(Band::from)
            .collect::<Vec<Band>>()
    }

    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn get_iso_lines(&self) -> Vec<IsoLine> {
        self.inner
            .read()
            .get_isos()
            .map(IsoLine::from)
            .collect::<Vec<IsoLine>>()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn remove_iso_line(&self, index: u64) {
        self.inner.write().remove_iso(index as usize);
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_yaml(&*self.inner.read(), &path)
    }

    fn set_iso_stroke(&self, index: u64, stroke: Option<Color>) {
        self.inner
            .write()
            .set_iso_stroke(index as usize, stroke.map(|color| color.into()));
    }

    fn set_iso_value(&self, index: u64, value: f64) {
        self.inner.write().set_iso_value(index as usize, value);
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }

    fn set_band_color(&self, index: u64, color: Color) {
        self.inner
            .write()
            .set_band(index as usize, palette::Band::Color(color.into()));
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

#[uniffi::export]
fn load_palette(path: String) -> Result<Palette, Error> {
    match read_from_yaml::<_, palette::Palette>(&path) {
        Ok(data) => Ok(Palette::from(data)),
        Err(err) => Err(err),
    }
}
