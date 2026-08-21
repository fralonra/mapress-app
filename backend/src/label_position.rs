use mapress_core::{styles::label::LabelAlign, vector::mark};

#[derive(uniffi::Enum)]
pub enum LabelPosition {
    AlignCenter,
    AlignLeft(f64),
    AlignTop(f64),
    AlignRight(f64),
    AlignBottom(f64),
}

impl From<&mark::LabelPosition> for LabelPosition {
    fn from(value: &mark::LabelPosition) -> LabelPosition {
        match value {
            mark::LabelPosition::Align(align) => match align {
                LabelAlign::Center => LabelPosition::AlignCenter,
                LabelAlign::Left(margin) => LabelPosition::AlignLeft(*margin),
                LabelAlign::Top(margin) => LabelPosition::AlignTop(*margin),
                LabelAlign::Right(margin) => LabelPosition::AlignRight(*margin),
                LabelAlign::Bottom(margin) => LabelPosition::AlignBottom(*margin),
            },
            mark::LabelPosition::Follow(line_string) => todo!(),
            mark::LabelPosition::Static(point) => todo!(),
        }
    }
}

impl Into<mark::LabelPosition> for LabelPosition {
    fn into(self) -> mark::LabelPosition {
        match self {
            LabelPosition::AlignCenter => mark::LabelPosition::Align(LabelAlign::Center),
            LabelPosition::AlignLeft(margin) => {
                mark::LabelPosition::Align(LabelAlign::Left(margin))
            }
            LabelPosition::AlignTop(margin) => mark::LabelPosition::Align(LabelAlign::Top(margin)),
            LabelPosition::AlignRight(margin) => {
                mark::LabelPosition::Align(LabelAlign::Right(margin))
            }
            LabelPosition::AlignBottom(margin) => {
                mark::LabelPosition::Align(LabelAlign::Bottom(margin))
            }
        }
    }
}
