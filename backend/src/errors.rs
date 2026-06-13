use std::fmt;

#[derive(Debug, uniffi::Error)]
pub enum Error {
    Io(String),
}

impl From<mapress_mpp::Error> for Error {
    fn from(value: mapress_mpp::Error) -> Self {
        match value {
            mapress_mpp::Error::InvalidFileName(path) => {
                Error::Io(format!("Invalid file name: {path}"))
            }
            mapress_mpp::Error::Io(error) => Error::Io(error.to_string()),
            mapress_mpp::Error::Ser(error) => Error::Io(error.to_string()),
            mapress_mpp::Error::Yaml(error) => Error::Io(error.to_string()),
        }
    }
}

impl fmt::Display for Error {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        match self {
            Error::Io(err) => write!(f, "{err}"),
        }
    }
}
