use std::sync::Arc;

use mapress_core::vector::{
    mark::{self, MarkData},
    symbol::{SymbolId, SymbolRef},
};
use parking_lot::RwLock;
use uuid::Uuid;

use crate::{errors::Error, primitive::Point};

#[derive(uniffi::Object)]
pub struct Mark {
    inner: Arc<RwLock<mark::Mark>>,
}

#[uniffi::export]
impl Mark {
    fn set_point_geo(&self, point: Point) -> Result<(), Error> {
        let MarkData::Point { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        *geo = point.into();
        Ok(())
    }

    fn set_symbol_ref(&self, symbol_set_id: String, symbol_id: SymbolId) -> Result<(), Error> {
        if let MarkData::Label(_) = self.inner.read().data {
            return Err(Error::UnmatchedMarkType);
        }

        let Ok(symbol_set_id) = Uuid::parse_str(&symbol_set_id) else {
            return Err(Error::InvalidUuid(symbol_set_id));
        };

        match &mut self.inner.write().data {
            MarkData::Block { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            MarkData::Line { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            MarkData::Point { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            _ => unreachable!(),
        }
        Ok(())
    }
}

impl From<mark::Mark> for Mark {
    fn from(value: mark::Mark) -> Self {
        Mark::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<mark::Mark>>> for Mark {
    fn from(value: Arc<RwLock<mark::Mark>>) -> Self {
        Mark { inner: value }
    }
}
