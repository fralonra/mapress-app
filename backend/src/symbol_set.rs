use std::sync::Arc;

use aict::{Factory, FactoryBuilder};
use mapress_core::vector::symbol::{self, SymbolId, SymbolRef};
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

    fn duplicate_symbol(&self, symbol: &Symbol) -> Result<Symbol, Error> {
        let id = self.symbol_id_factory.write().next()?;

        let mut symbol = (*symbol.inner.read()).clone();
        symbol.id = id;

        let symbol = Symbol::from((SymbolRef::new(self.inner.read().id, id), symbol));
        self.inner.write().data.insert(id, symbol.inner.clone());

        Ok(symbol)
    }

    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_symbol(&self, id: SymbolId) -> Result<Symbol, Error> {
        let symbol_set = self.inner.read();
        symbol_set
            .data
            .get(&id)
            .map(|symbol| Symbol::from((SymbolRef::new(symbol_set.id, id), symbol.clone())))
            .ok_or(Error::InvalidSymbolId(id))
    }

    fn get_symbols(&self) -> Vec<Arc<Symbol>> {
        let symbol_set = self.inner.read();
        symbol_set
            .data
            .iter()
            .map(|(id, symbol)| {
                Arc::new(Symbol::from((
                    SymbolRef::new(symbol_set.id, *id),
                    symbol.clone(),
                )))
            })
            .collect::<Vec<Arc<Symbol>>>()
    }

    fn new_block(&self) -> Result<SymbolId, Error> {
        let id = self.symbol_id_factory.write().next()?;

        let symbol = symbol::Symbol::new_block(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Ok(id)
    }

    fn new_line(&self) -> Result<SymbolId, Error> {
        let id = self.symbol_id_factory.write().next()?;

        let symbol = symbol::Symbol::new_line(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Ok(id)
    }

    fn new_point(&self) -> Result<SymbolId, Error> {
        let id = self.symbol_id_factory.write().next()?;

        let symbol = symbol::Symbol::new_point(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Ok(id)
    }

    fn remove_symbol(&self, id: SymbolId) -> Result<(), Error> {
        if self.inner.write().data.remove(&id).is_none() {
            return Err(Error::InvalidSymbolId(id));
        }

        self.symbol_id_factory.write().remove(id);
        Ok(())
    }

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_yaml::<_, symbol::SymbolSet>(&self.inner.read(), &path)
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }

    fn set_symbol(&self, id: SymbolId, symbol: &Symbol) {
        self.inner.write().data.insert(id, symbol.inner.clone());
        let _ = self.symbol_id_factory.write().take_up(id);
    }
}

impl From<symbol::SymbolSet> for SymbolSet {
    fn from(value: symbol::SymbolSet) -> Self {
        let mut symbol_id_factory = FactoryBuilder::new().rewind(true).build();
        symbol_id_factory
            .consume(value.data.keys().copied())
            .expect("This should never panic");

        SymbolSet {
            inner: Arc::new(RwLock::new(value)),
            symbol_id_factory: Arc::new(RwLock::new(symbol_id_factory)),
        }
    }
}

#[uniffi::export]
fn clone_symbol_set(src_symbol_set: &SymbolSet) -> SymbolSet {
    let symbol_set = SymbolSet::new();
    {
        let mut inner = symbol_set.inner.write();
        let mut factory = symbol_set.symbol_id_factory.write();

        for (id, src_symbol) in &src_symbol_set.inner.read().data {
            let symbol = (src_symbol.read()).clone();
            inner.data.insert(*id, Arc::new(RwLock::new(symbol)));

            factory.take_up(*id).expect("This should never panic");
        }
    }

    symbol_set
}

#[uniffi::export]
fn load_symbol_set(path: String) -> Result<SymbolSet, Error> {
    match read_from_yaml::<_, symbol::SymbolSet>(&path) {
        Ok(data) => Ok(SymbolSet::from(data)),
        Err(err) => Err(err),
    }
}
