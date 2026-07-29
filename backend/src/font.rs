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

impl Into<font::FontSlant> for FontSlant {
    fn into(self) -> font::FontSlant {
        match self {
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

impl Into<font::FontWeight> for FontWeight {
    fn into(self) -> font::FontWeight {
        match self {
            FontWeight::Bold => font::FontWeight::Bold,
            FontWeight::Normal => font::FontWeight::Normal,
            FontWeight::Thin => font::FontWeight::Thin,
        }
    }
}
