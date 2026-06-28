use std::sync::Arc;

use aict::{Factory, FactoryBuilder};
use mapress_core::vector::symbol::{self, SymbolId};
use parking_lot::RwLock;

use crate::{
    errors::Error,
    io::{read_from_yaml, write_to_yaml},
    symbol::Symbol,
};

#[derive(uniffi::Object)]
pub struct SymbolSet {
    pub inner: Arc<RwLock<symbol::SymbolSet>>,
    symbol_id_factory: Arc<RwLock<Factory<SymbolId>>>,
}

#[uniffi::export]
impl SymbolSet {
    #[uniffi::constructor]
    fn new() -> Self {
        SymbolSet::from(symbol::SymbolSet::default())
    }

    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_symbol(&self, id: SymbolId) -> Option<Arc<Symbol>> {
        self.inner
            .read()
            .data
            .get(&id)
            .map(|symbol| Arc::new(Symbol::from((id, symbol.clone()))))
    }

    fn get_symbols(&self) -> Vec<Arc<Symbol>> {
        self.inner
            .read()
            .data
            .iter()
            .map(|(id, symbol)| Arc::new(Symbol::from((*id, symbol.clone()))))
            .collect::<Vec<Arc<Symbol>>>()
    }

    fn new_block(&self) -> Option<SymbolId> {
        let Ok(id) = self.symbol_id_factory.write().next() else {
            return None;
        };

        let symbol = symbol::Symbol::new_block(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Some(id)
    }

    fn new_line(&self) -> Option<SymbolId> {
        let Ok(id) = self.symbol_id_factory.write().next() else {
            return None;
        };

        let symbol = symbol::Symbol::new_line(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Some(id)
    }

    fn new_point(&self) -> Option<SymbolId> {
        let Ok(id) = self.symbol_id_factory.write().next() else {
            return None;
        };

        let symbol = symbol::Symbol::new_point(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Some(id)
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_yaml::<_, symbol::SymbolSet>(&self.inner.read(), &path)
            .map_err(|err| Error::from(err))
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }
}

impl From<symbol::SymbolSet> for SymbolSet {
    fn from(value: symbol::SymbolSet) -> Self {
        let mut symbol_id_factory = FactoryBuilder::new().rewind(true).build();
        symbol_id_factory
            .consume(value.data.keys().map(|id| *id))
            .expect("This should never panic");

        SymbolSet {
            inner: Arc::new(RwLock::new(value)),
            symbol_id_factory: Arc::new(RwLock::new(symbol_id_factory)),
        }
    }
}

#[uniffi::export]
fn load_symbol_set(path: String) -> Result<SymbolSet, Error> {
    match read_from_yaml::<_, symbol::SymbolSet>(&path) {
        Ok(data) => Ok(SymbolSet::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}
