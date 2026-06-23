use std::sync::Arc;

use aict::FactoryBuilder;
use mapress_core::vector::symbol::SymbolId;
use mapress_mpp::write_to_file;
use parking_lot::RwLock;

use crate::{CoreSymbol, CoreSymbolSet, Symbol, SymbolSet, errors::Error};

#[uniffi::export]
impl SymbolSet {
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

        let symbol = CoreSymbol::new_block(id);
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

        let symbol = CoreSymbol::new_line(id);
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

        let symbol = CoreSymbol::new_point(id);
        self.inner
            .write()
            .data
            .insert(id, Arc::new(RwLock::new(symbol)));

        Some(id)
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
