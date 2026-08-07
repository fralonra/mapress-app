use mapress_core::{styles::label::LabelAlign, vector::mark};

#[derive(uniffi::Enum)]
pub enum LabelPosition {
    AlignLeft(f64),
    AlignTop(f64),
    AlignRight(f64),
    AlignBottom(f64),
}

impl From<&mark::LabelPosition> for LabelPosition {
    fn from(value: &mark::LabelPosition) -> LabelPosition {
        match value {
            mark::LabelPosition::Align(align, margin) => match align {
                LabelAlign::Left => LabelPosition::AlignLeft(*margin),
                LabelAlign::Top => LabelPosition::AlignTop(*margin),
                LabelAlign::Right => LabelPosition::AlignRight(*margin),
                LabelAlign::Bottom => LabelPosition::AlignBottom(*margin),
            },
            mark::LabelPosition::Follow(line_string) => todo!(),
            mark::LabelPosition::Static(point) => todo!(),
        }
    }
}

impl Into<mark::LabelPosition> for LabelPosition {
    fn into(self) -> mark::LabelPosition {
        match self {
            LabelPosition::AlignLeft(margin) => {
                mark::LabelPosition::Align(LabelAlign::Left, margin)
            }
            LabelPosition::AlignTop(margin) => mark::LabelPosition::Align(LabelAlign::Top, margin),
            LabelPosition::AlignRight(margin) => {
                mark::LabelPosition::Align(LabelAlign::Right, margin)
            }
            LabelPosition::AlignBottom(margin) => {
                mark::LabelPosition::Align(LabelAlign::Bottom, margin)
            }
        }
    }
}
