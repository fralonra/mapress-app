use std::sync::Arc;

use mapress_mpp::write_to_file;
use parking_lot::RwLock;

use crate::{CoreSymbolSet, SymbolSet, errors::Error};

#[uniffi::export]
impl SymbolSet {
    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_file::<_, CoreSymbolSet>(&self.inner.read(), &path).map_err(|err| Error::from(err))
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }
}

impl From<CoreSymbolSet> for SymbolSet {
    fn from(value: CoreSymbolSet) -> Self {
        SymbolSet {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
