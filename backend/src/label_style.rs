use mapress_core::styles::{font, label, text};

use crate::{
    color::Color,
    font::{FontSlant, FontWeight},
};

#[derive(uniffi::Record)]
pub struct LabelStyle {
    line_through: bool,
    overline: bool,
    underline: bool,

    fill: Color,

    family: String,
    size: f64,
    slant: FontSlant,
    weight: FontWeight,

    letter_spacing: f64,
    stroke: Option<Color>,
    stroke_width: f64,
}

impl From<label::LabelStyle> for LabelStyle {
    fn from(value: label::LabelStyle) -> Self {
        LabelStyle::from(&value)
    }
}

impl From<&label::LabelStyle> for LabelStyle {
    fn from(value: &label::LabelStyle) -> Self {
        LabelStyle {
            line_through: value.decoration.line_through,
            overline: value.decoration.overline,
            underline: value.decoration.underline,
            fill: Color::from(value.fill),
            family: value.font.family.clone(),
            size: value.font.size,
            slant: FontSlant::from(value.font.slant),
            weight: FontWeight::from(value.font.weight),
            letter_spacing: value.letter_spacing,
            stroke: value.stroke.map(|stroke| Color::from(stroke)),
            stroke_width: value.stroke_width,
        }
    }
}

impl Into<label::LabelStyle> for LabelStyle {
    fn into(self) -> label::LabelStyle {
        label::LabelStyle {
            decoration: text::TextDecoration {
                line_through: self.line_through,
                overline: self.overline,
                underline: self.underline,
            },
            fill: self.fill.into(),
            font: font::FontStyle {
                family: self.family.clone(),
                size: self.size,
                slant: self.slant.into(),
                weight: self.weight.into(),
            },
            letter_spacing: self.letter_spacing,
            stroke: self.stroke.map(|stroke| stroke.into()),
            stroke_width: self.stroke_width,
        }
    }
}
