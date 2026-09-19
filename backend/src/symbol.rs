use std::sync::Arc;

use mapress_core::vector::symbol::{self, SymbolId, SymbolRef, SymbolStyle};
use parking_lot::RwLock;

use crate::{
    element::{BlockElement, LineElement, PointElement},
    errors::Error,
    label_style::LabelStyle,
};

#[derive(uniffi::Object)]
pub struct Symbol {
    id: SymbolRef,
    pub inner: Arc<RwLock<symbol::Symbol>>,
}

#[uniffi::export]
impl Symbol {
    fn get_block_element(&self, index: u64) -> Result<BlockElement, Error> {
        let SymbolStyle::Block { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let element = elements
            .get(index as usize)
            .ok_or(Error::InvalidIndex(index, elements.len() as u64))?;
        Ok(BlockElement::from(element.clone()))
    }

    fn get_block_elements(&self) -> Result<Vec<Arc<BlockElement>>, Error> {
        let SymbolStyle::Block { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        Ok(elements
            .iter()
            .map(|element| Arc::new(BlockElement::from(element.clone())))
            .collect::<Vec<Arc<BlockElement>>>())
    }

    fn get_desc(&self) -> String {
        self.inner.read().desc.clone()
    }

    fn get_id(&self) -> SymbolId {
        self.id.symbol
    }

    fn get_label_style(&self) -> LabelStyle {
        LabelStyle::from(&self.inner.read().label_style)
    }

    fn get_line_element(&self, index: u64) -> Result<LineElement, Error> {
        let SymbolStyle::Line { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let element = elements
            .get(index as usize)
            .ok_or(Error::InvalidIndex(index, elements.len() as u64))?;
        Ok(LineElement::from(element.clone()))
    }

    fn get_line_elements(&self) -> Result<Vec<Arc<LineElement>>, Error> {
        let SymbolStyle::Line { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        Ok(elements
            .iter()
            .map(|element| Arc::new(LineElement::from(element.clone())))
            .collect::<Vec<Arc<LineElement>>>())
    }

    fn get_point_element(&self, index: u64) -> Result<PointElement, Error> {
        let SymbolStyle::Point { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let element = elements
            .get(index as usize)
            .ok_or(Error::InvalidIndex(index, elements.len() as u64))?;
        Ok(PointElement::from(element.clone()))
    }

    fn get_point_elements(&self) -> Result<Vec<Arc<PointElement>>, Error> {
        let SymbolStyle::Point { elements } = &self.inner.read().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        Ok(elements
            .iter()
            .map(|element| Arc::new(PointElement::from(element.clone())))
            .collect::<Vec<Arc<PointElement>>>())
    }

    fn get_symbol_set(&self) -> String {
        self.id.symbol_set.to_string()
    }

    fn is_block(&self) -> bool {
        self.inner.read().is_block()
    }

    fn is_line(&self) -> bool {
        self.inner.read().is_line()
    }

    fn is_point(&self) -> bool {
        self.inner.read().is_point()
    }

    fn new_block_element(&self) -> Result<u64, Error> {
        let SymbolStyle::Block { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        elements.push(Arc::new(RwLock::new(symbol::BlockElement::default())));
        Ok(elements.len() as u64 - 1)
    }

    fn new_line_element(&self) -> Result<u64, Error> {
        let SymbolStyle::Line { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        elements.push(Arc::new(RwLock::new(symbol::LineElement::default())));
        Ok(elements.len() as u64 - 1)
    }

    fn new_point_element(&self) -> Result<u64, Error> {
        let SymbolStyle::Point { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        elements.push(Arc::new(RwLock::new(symbol::PointElement::default())));
        Ok(elements.len() as u64 - 1)
    }

    fn remove_block_element(&self, index: u64) -> Result<(), Error> {
        let SymbolStyle::Block { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let limit = elements.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        elements.remove(index as usize);
        Ok(())
    }

    fn remove_line_element(&self, index: u64) -> Result<(), Error> {
        let SymbolStyle::Line { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let limit = elements.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        elements.remove(index as usize);
        Ok(())
    }

    fn remove_point_element(&self, index: u64) -> Result<(), Error> {
        let SymbolStyle::Point { elements } = &mut self.inner.write().style else {
            return Err(Error::UnmatchedSymbolType);
        };

        let limit = elements.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        elements.remove(index as usize);
        Ok(())
    }

    fn set_desc(&self, desc: String) {
        self.inner.write().desc = desc;
    }

    fn set_label_style(&self, label_style: LabelStyle) {
        self.inner.write().label_style = label_style.into();
    }
}

impl From<(SymbolRef, symbol::Symbol)> for Symbol {
    fn from((id, value): (SymbolRef, symbol::Symbol)) -> Self {
        Symbol::from((id, Arc::new(RwLock::new(value))))
    }
}

impl From<(SymbolRef, Arc<RwLock<symbol::Symbol>>)> for Symbol {
    fn from((id, value): (SymbolRef, Arc<RwLock<symbol::Symbol>>)) -> Self {
        Symbol { id, inner: value }
    }
}

#[uniffi::export]
fn clone_symbol(symbol: &Symbol) -> Symbol {
    Symbol::from((symbol.id.clone(), (*symbol.inner.read()).clone()))
}

#[uniffi::export]
fn is_symbols_equal(a: &Symbol, b: &Symbol) -> bool {
    *(a.inner.read()) == *(b.inner.read())
}
