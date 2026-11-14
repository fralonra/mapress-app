use std::sync::Arc;

use mapress_core::{
    styles::label,
    vector::mark::{self, LabelConfig, LabelOrientation},
};
use parking_lot::RwLock;

use crate::{
    color::Color,
    font::{FontSlant, FontWeight},
    label_position::LabelPosition,
    label_style::LabelStyle,
    primitive::Point,
};

#[derive(uniffi::Object)]
pub struct Label {
    pub inner: Arc<RwLock<mark::Label>>,
}

#[uniffi::export]
impl Label {
    fn get_decoration_line_through(&self) -> Option<bool> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.decoration.line_through)
    }

    fn get_decoration_overline(&self) -> Option<bool> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.decoration.overline)
    }

    fn get_decoration_underline(&self) -> Option<bool> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.decoration.underline)
    }

    fn get_fill(&self) -> Option<Color> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| Color::from(style.fill))
    }

    fn get_font_family(&self) -> Option<String> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.font.family.clone())
    }

    fn get_font_size(&self) -> Option<f64> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.font.size)
    }

    fn get_font_slant(&self) -> Option<FontSlant> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| FontSlant::from(style.font.slant))
    }

    fn get_font_weight(&self) -> Option<FontWeight> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| FontWeight::from(style.font.weight))
    }

    fn get_letter_spacing(&self) -> Option<f64> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| style.letter_spacing)
    }

    fn get_offset(&self) -> Option<Point> {
        self.inner
            .read()
            .config
            .as_ref()
            .map(|config| config.offset.map(|offset| Point::from(offset)))
            .flatten()
    }

    fn get_position(&self) -> LabelPosition {
        LabelPosition::from(&self.inner.read().position)
    }

    fn get_style(&self) -> Option<LabelStyle> {
        self.inner
            .read()
            .style
            .as_ref()
            .map(|style| LabelStyle::from(style))
    }

    fn get_text(&self) -> String {
        self.inner.read().text.clone()
    }

    fn is_horizontal(&self) -> bool {
        self.inner.read().orientation == LabelOrientation::Horizontal
    }

    fn set_decoration_line_through(&self, line_through: bool) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.decoration.line_through = line_through;
        }
    }

    fn set_decoration_overline(&self, overline: bool) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.decoration.overline = overline;
        }
    }

    fn set_decoration_underline(&self, underline: bool) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.decoration.underline = underline;
        }
    }

    fn set_fill(&self, fill: Color) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.fill = fill.into();
        }
    }

    fn set_font_family(&self, family: String) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.font.family = family;
        }
    }

    fn set_font_size(&self, size: f64) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.font.size = size;
        }
    }

    fn set_font_slant(&self, slant: FontSlant) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.font.slant = slant.into();
        }
    }

    fn set_font_weight(&self, weight: FontWeight) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.font.weight = weight.into();
        }
    }

    fn set_horizontal(&self, horizontal: bool) {
        self.inner.write().orientation = if horizontal {
            LabelOrientation::Horizontal
        } else {
            LabelOrientation::Vertical
        };
    }

    fn set_letter_spacing(&self, spacing: f64) {
        let mut label = self.inner.write();
        if label.style.is_none() {
            label.style = Some(label::LabelStyle::default());
        }

        if let Some(style) = &mut label.style {
            style.letter_spacing = spacing;
        }
    }

    fn set_offset(&self, offset: Option<Point>) {
        let mut label = self.inner.write();
        if label.config.is_none() {
            label.config = Some(LabelConfig::default());
        }

        if let Some(config) = &mut label.config {
            config.offset = offset.map(|offset| offset.into());
        }
    }

    fn set_position(&self, position: LabelPosition) {
        self.inner.write().position = position.into();
    }

    fn set_style(&self, style: Option<LabelStyle>) {
        self.inner.write().style = style.map(|style| style.into());
    }

    fn set_text(&self, text: String) {
        self.inner.write().text = text;
    }
}

impl From<mark::Label> for Label {
    fn from(value: mark::Label) -> Self {
        Label::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<mark::Label>>> for Label {
    fn from(value: Arc<RwLock<mark::Label>>) -> Self {
        Label { inner: value }
    }
}

impl Into<mark::Label> for Label {
    fn into(self) -> mark::Label {
        let mark = self.inner.read();
        mark::Label {
            text: mark.text.clone(),
            orientation: mark.orientation,
            position: mark.position.clone(),
            style: mark.style.clone(),
            config: mark.config.clone(),
        }
    }
}
