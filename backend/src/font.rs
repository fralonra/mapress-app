use mapress_core::styles::font;

#[derive(uniffi::Enum)]
pub enum FontSlant {
    Italic,
    Normal,
    Oblique,
}

impl From<font::FontSlant> for FontSlant {
    fn from(value: font::FontSlant) -> Self {
        match value {
            font::FontSlant::Italic => FontSlant::Italic,
            font::FontSlant::Normal => FontSlant::Normal,
            font::FontSlant::Oblique => FontSlant::Oblique,
        }
    }
}

impl From<FontSlant> for font::FontSlant {
    fn from(value: FontSlant) -> font::FontSlant {
        match value {
            FontSlant::Italic => font::FontSlant::Italic,
            FontSlant::Normal => font::FontSlant::Normal,
            FontSlant::Oblique => font::FontSlant::Oblique,
        }
    }
}

#[derive(uniffi::Enum)]
pub enum FontWeight {
    Bold,
    Normal,
    Thin,
}

impl From<font::FontWeight> for FontWeight {
    fn from(value: font::FontWeight) -> Self {
        match value {
            font::FontWeight::Bold => FontWeight::Bold,
            font::FontWeight::Normal => FontWeight::Normal,
            font::FontWeight::Thin => FontWeight::Thin,
        }
    }
}

impl From<FontWeight> for font::FontWeight {
    fn from(value: FontWeight) -> font::FontWeight {
        match value {
            FontWeight::Bold => font::FontWeight::Bold,
            FontWeight::Normal => font::FontWeight::Normal,
            FontWeight::Thin => font::FontWeight::Thin,
        }
    }
}
