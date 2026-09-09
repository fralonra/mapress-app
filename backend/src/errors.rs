use std::{fmt, io};

use mapress_core::{
    layer::LayerId,
    vector::{mark::MarkId, symbol::SymbolId},
};

#[derive(Debug, uniffi::Error)]
pub enum Error {
    ErrorIdGeneration(String),
    Image(String),
    Io(String),
    Mpp(String),

    LayerAlreadyExisted(LayerId),
    MarkAlreadyExisted(MarkId),

    DocumentLimitReached,
    LayerLimitReached,

    InvalidDataLength(u64, u64),
    InvalidIndex(u64, u64),
    InvalidLayerId(LayerId),
    InvalidMarkId(MarkId),
    InvalidSymbolId(SymbolId),
    InvalidUuid(String),

    UnmatchedLayerType,
    UnmatchedMarkType,
    UnmatchedPatternType,
    UnmatchedSymbolType,
}

impl From<image::error::ImageError> for Error {
    fn from(value: image::error::ImageError) -> Self {
        Error::Image(value.to_string())
    }
}

impl From<io::Error> for Error {
    fn from(value: io::Error) -> Self {
        Error::Io(value.to_string())
    }
}

impl From<aict::Error<u64>> for Error {
    fn from(value: aict::Error<u64>) -> Self {
        Error::ErrorIdGeneration(value.to_string())
    }
}

impl From<mapress_mpp::Error> for Error {
    fn from(value: mapress_mpp::Error) -> Self {
        match value {
            mapress_mpp::Error::Binrw(error) => Error::Mpp(format!("{error}")),
            mapress_mpp::Error::Image(error) => Error::Image(format!("{error}")),
            mapress_mpp::Error::InvalidFileName(path) => {
                Error::Io(format!("Invalid file name: {path}"))
            }
            mapress_mpp::Error::Io(error) => Error::Io(error.to_string()),
            mapress_mpp::Error::Pco(pco_error) => Error::Mpp(format!("{pco_error}")),
            mapress_mpp::Error::MaxDocumentLimitReached => {
                Error::Mpp(format!("Max document limit reached"))
            }
            mapress_mpp::Error::MaxLayerLimitReached => {
                Error::Mpp(format!("Max layer limit reached"))
            }
            mapress_mpp::Error::MaxMarkLimitReached => {
                Error::Mpp(format!("Max mark limit reached"))
            }
        }
    }
}

impl From<serde_saphyr::Error> for Error {
    fn from(value: serde_saphyr::Error) -> Self {
        Error::Io(value.to_string())
    }
}

impl From<serde_saphyr::ser::Error> for Error {
    fn from(value: serde_saphyr::ser::Error) -> Self {
        Error::Io(value.to_string())
    }
}

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Error::ErrorIdGeneration(err) => write!(f, "Aict error: {err}"),
            Error::Image(err) => write!(f, "Image error: {err}"),
            Error::Io(err) => write!(f, "IO error: {err}"),
            Error::Mpp(err) => write!(f, "Mpp error: {err}"),

            Error::LayerAlreadyExisted(id) => write!(f, "Layer {id} already existed"),
            Error::MarkAlreadyExisted(id) => write!(f, "Mark {id} already existed"),

            Error::DocumentLimitReached => {
                write!(f, "Document limit reached")
            }
            Error::LayerLimitReached => {
                write!(f, "Layer limit reached")
            }

            Error::InvalidDataLength(len, correct_len) => {
                write!(
                    f,
                    "Invalid data length {len}, while the correct length of the data structure should be {correct_len}"
                )
            }
            Error::InvalidIndex(index, size) => {
                write!(
                    f,
                    "Invalid index {index}, while the size of the data structure is {size}"
                )
            }
            Error::InvalidLayerId(id) => write!(f, "Invalid layer id: {id}"),
            Error::InvalidMarkId(id) => write!(f, "Invalid mark id: {id}"),
            Error::InvalidSymbolId(id) => write!(f, "Invalid symbol id: {id}"),
            Error::InvalidUuid(id) => write!(f, "Invalid uuid: {id}"),

            Error::UnmatchedLayerType => write!(f, "Unmatched layer type"),
            Error::UnmatchedMarkType => write!(f, "Unmatched mark type"),
            Error::UnmatchedPatternType => write!(f, "Unmatched pattern type"),
            Error::UnmatchedSymbolType => write!(f, "Unmatched symbol type"),
        }
    }
}
