use mapress_core::vector::mark;

use crate::primitive::Point;

#[derive(uniffi::Enum)]
pub enum ExternalType {
    Image(Point),
}

impl Into<mark::ExternalType> for ExternalType {
    fn into(self) -> mark::ExternalType {
        match self {
            ExternalType::Image(point) => mark::ExternalType::Image(point.into()),
        }
    }
}

#[derive(uniffi::Record)]
pub struct External {
    pub id: String,
    pub ty: ExternalType,
}
