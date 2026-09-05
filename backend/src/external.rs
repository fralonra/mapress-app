use mapress_core::vector::mark::{self, ExternalId};

use crate::{errors::Error, primitive::Point};

#[derive(uniffi::Enum)]
pub enum ExternalType {
    Image(Point),
}

impl From<mark::ExternalType> for ExternalType {
    fn from(value: mark::ExternalType) -> Self {
        match value {
            mark::ExternalType::Image(point) => ExternalType::Image(Point::from(point)),
        }
    }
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

impl From<&mark::External> for External {
    fn from(value: &mark::External) -> Self {
        External {
            id: value.id.to_string(),
            ty: ExternalType::from(value.ty),
        }
    }
}

impl TryInto<mark::External> for External {
    type Error = Error;

    fn try_into(self) -> Result<mark::External, Self::Error> {
        Ok(mark::External {
            id: ExternalId::parse_str(&self.id).map_err(|_| Error::InvalidUuid(self.id))?,
            ty: self.ty.into(),
        })
    }
}
