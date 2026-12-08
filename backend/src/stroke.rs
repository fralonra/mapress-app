use mapress_core::styles::stroke;

use crate::color::Color;

#[derive(uniffi::Enum)]
pub enum Stroke {
    Color(Color),
}

impl From<&stroke::Stroke> for Stroke {
    fn from(value: &stroke::Stroke) -> Stroke {
        match value {
            stroke::Stroke::Color(color) => Stroke::Color(Color::from(color)),
        }
    }
}

impl From<Stroke> for stroke::Stroke {
    fn from(value: Stroke) -> stroke::Stroke {
        match value {
            Stroke::Color(color) => stroke::Stroke::Color(color.into()),
        }
    }
}
