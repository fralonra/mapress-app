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
            stroke: value.stroke.map(Color::from),
            stroke_width: value.stroke_width,
        }
    }
}

impl From<LabelStyle> for label::LabelStyle {
    fn from(value: LabelStyle) -> label::LabelStyle {
        label::LabelStyle {
            decoration: text::TextDecoration {
                line_through: value.line_through,
                overline: value.overline,
                underline: value.underline,
            },
            fill: value.fill.into(),
            font: font::FontStyle {
                family: value.family.clone(),
                size: value.size,
                slant: value.slant.into(),
                weight: value.weight.into(),
            },
            letter_spacing: value.letter_spacing,
            stroke: value.stroke.map(|stroke| stroke.into()),
            stroke_width: value.stroke_width,
        }
    }
}
