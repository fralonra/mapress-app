use mapress_core::styles::fill;

use crate::{color::Color, pattern::Pattern};

#[derive(uniffi::Enum)]
pub enum Fill {
    Color(Color),
    Pattern(Pattern),
}

impl From<&fill::Fill> for Fill {
    fn from(value: &fill::Fill) -> Fill {
        match value {
            fill::Fill::Color(color) => Fill::Color(Color::from(color)),
            fill::Fill::Pattern(pattern) => Fill::Pattern(Pattern::from(pattern)),
        }
    }
}

impl Into<fill::Fill> for Fill {
    fn into(self) -> fill::Fill {
        match self {
            Fill::Color(color) => fill::Fill::Color(color.into()),
            Fill::Pattern(pattern) => fill::Fill::Pattern(pattern.into()),
        }
    }
}
