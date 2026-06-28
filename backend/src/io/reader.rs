use std::{fs::File, io::BufReader, path::Path};

use serde::de::DeserializeOwned;

use crate::errors::Error;

pub fn read_from_yaml<P, T>(path: P) -> Result<T, Error>
where
    P: AsRef<Path>,
    T: DeserializeOwned + 'static,
{
    let file = File::open(&path)?;
    let data = serde_saphyr::from_reader(BufReader::new(file))?;

    Ok(data)
}
