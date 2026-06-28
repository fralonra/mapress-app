use std::fmt;

#[derive(Debug, uniffi::Error)]
pub enum Error {
    Io(String),
    InvalidUuid(String),
    UnmatchedMarkType,
}

impl From<std::io::Error> for Error {
    fn from(value: std::io::Error) -> Self {
        Error::Io(value.to_string())
    }
}

impl From<mapress_mpp::Error> for Error {
    fn from(value: mapress_mpp::Error) -> Self {
        match value {
            mapress_mpp::Error::InvalidFileName(path) => {
                Error::Io(format!("Invalid file name: {path}"))
            }
            mapress_mpp::Error::Io(error) => Error::Io(error.to_string()),
            mapress_mpp::Error::RmpEncode(error) => Error::Io(error.to_string()),
            mapress_mpp::Error::RmpDecode(error) => Error::Io(error.to_string()),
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
            Error::Io(err) => write!(f, "{err}"),
            Error::InvalidUuid(id) => write!(f, "Invalid uuid: {id}"),
            Error::UnmatchedMarkType => write!(f, "Unmatched mark type"),
        }
    }
}
