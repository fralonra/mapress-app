use std::sync::Arc;

use mapress_core::vector::symbol::{self, SymbolId, SymbolStyle};
use parking_lot::RwLock;

use crate::element::{BlockElement, LineElement, PointElement};

#[derive(uniffi::Object)]
pub struct Symbol {
    id: SymbolId,
    inner: Arc<RwLock<symbol::Symbol>>,
}

#[uniffi::export]
impl Symbol {
    fn get_block_element(&self, index: u64) -> Option<Arc<BlockElement>> {
        let SymbolStyle::Block { elements } = &self.inner.read().style else {
            return None;
        };

        elements
            .get(index as usize)
            .map(|element| Arc::new(BlockElement::from(element.clone())))
    }

    fn get_block_elements(&self) -> Vec<Arc<BlockElement>> {
        let SymbolStyle::Block { elements } = &self.inner.read().style else {
            return vec![];
        };

        elements
            .iter()
            .map(|element| Arc::new(BlockElement::from(element.clone())))
            .collect::<Vec<Arc<BlockElement>>>()
    }

    fn get_desc(&self) -> String {
        self.inner.read().desc.clone()
    }

    fn get_id(&self) -> u64 {
        self.id
    }

    fn get_line_element(&self, index: u64) -> Option<Arc<LineElement>> {
        let SymbolStyle::Line { elements } = &self.inner.read().style else {
            return None;
        };

        elements
            .get(index as usize)
            .map(|element| Arc::new(LineElement::from(element.clone())))
    }

    fn get_line_elements(&self) -> Vec<Arc<LineElement>> {
        let SymbolStyle::Line { elements } = &self.inner.read().style else {
            return vec![];
        };

        elements
            .iter()
            .map(|element| Arc::new(LineElement::from(element.clone())))
            .collect::<Vec<Arc<LineElement>>>()
    }

    fn get_point_element(&self, index: u64) -> Option<Arc<PointElement>> {
        let SymbolStyle::Point { elements } = &self.inner.read().style else {
            return None;
        };

        elements
            .get(index as usize)
            .map(|element| Arc::new(PointElement::from(element.clone())))
    }

    fn get_point_elements(&self) -> Vec<Arc<PointElement>> {
        let SymbolStyle::Point { elements } = &self.inner.read().style else {
            return vec![];
        };

        elements
            .iter()
            .map(|element| Arc::new(PointElement::from(element.clone())))
            .collect::<Vec<Arc<PointElement>>>()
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

    fn new_block_element(&self) {
        let SymbolStyle::Block { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.push(Arc::new(RwLock::new(symbol::BlockElement::default())));
    }

    fn new_line_element(&self) {
        let SymbolStyle::Line { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.push(Arc::new(RwLock::new(symbol::LineElement::default())));
    }

    fn new_point_element(&self) {
        let SymbolStyle::Point { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.push(Arc::new(RwLock::new(symbol::PointElement::default())));
    }

    fn remove_block_element(&self, index: u64) {
        let SymbolStyle::Block { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.remove(index as usize);
    }

    fn remove_line_element(&self, index: u64) {
        let SymbolStyle::Line { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.remove(index as usize);
    }

    fn remove_point_element(&self, index: u64) {
        let SymbolStyle::Point { elements } = &mut self.inner.write().style else {
            return;
        };

        elements.remove(index as usize);
    }

    fn set_desc(&self, desc: String) {
        self.inner.write().desc = desc;
    }
}

impl From<(SymbolId, symbol::Symbol)> for Symbol {
    fn from((id, value): (SymbolId, symbol::Symbol)) -> Self {
        Symbol::from((id, Arc::new(RwLock::new(value))))
    }
}

impl From<(SymbolId, Arc<RwLock<symbol::Symbol>>)> for Symbol {
    fn from((id, value): (SymbolId, Arc<RwLock<symbol::Symbol>>)) -> Self {
        Symbol { id, inner: value }
    }
}
