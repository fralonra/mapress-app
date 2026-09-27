use std::sync::Arc;

use mapress_core::vector::symbol;
use parking_lot::RwLock;

use crate::{
    errors::Error,
    fill::Fill,
    line::{LineCap, LineJoin},
    pattern::{Pattern, PatternExtendRule},
    stroke::Stroke,
};

#[derive(uniffi::Object)]
pub struct BlockElement {
    inner: Arc<RwLock<symbol::BlockElement>>,
}

#[uniffi::export]
impl BlockElement {
    fn get_extend_rule(&self) -> PatternExtendRule {
        PatternExtendRule::from(self.inner.read().extend_rule)
    }

    fn get_fill(&self) -> Option<Fill> {
        self.inner.read().fill.as_ref().map(|fill| Fill::from(fill))
    }

    fn get_stroke(&self) -> Vec<Arc<LineElement>> {
        self.inner
            .read()
            .stroke
            .iter()
            .map(|line| Arc::new(LineElement::from(line.clone())))
            .collect::<Vec<Arc<LineElement>>>()
    }

    fn get_stroke_element(&self, index: u64) -> Result<LineElement, Error> {
        let stroke = &self.inner.read().stroke;

        let element = stroke
            .get(index as usize)
            .ok_or(Error::InvalidIndex(index, stroke.len() as u64))?;
        Ok(LineElement::from(element.clone()))
    }

    fn move_stroke_element(&self, from: u64, to: u64) -> Result<(), Error> {
        let stroke = &mut self.inner.write().stroke;

        let from = from as usize;
        if from >= stroke.len() {
            return Err(Error::InvalidIndex(from as u64, stroke.len() as u64));
        }

        let to = to as usize;
        if to >= stroke.len() {
            return Err(Error::InvalidIndex(to as u64, stroke.len() as u64));
        }

        stroke.swap(from, to);

        Ok(())
    }

    fn new_stroke_element(&self) -> Result<u64, Error> {
        let stroke = &mut self.inner.write().stroke;

        stroke.push(Arc::new(RwLock::new(symbol::LineElement::default())));
        Ok(stroke.len() as u64 - 1)
    }

    fn remove_stroke_element(&self, index: u64) -> Result<(), Error> {
        let limit = self.inner.read().stroke.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        self.inner.write().stroke.remove(index as usize);
        Ok(())
    }

    fn set_extend_rule(&self, rule: PatternExtendRule) {
        self.inner.write().extend_rule = rule.into();
    }

    fn set_fill(&self, fill: Option<Fill>) {
        self.inner.write().fill = fill.map(|fill| fill.into());
    }

    fn set_stroke(&self, stroke: Vec<Arc<LineElement>>) {
        self.inner.write().stroke = stroke
            .iter()
            .map(|line| line.inner.clone())
            .collect::<Vec<Arc<RwLock<symbol::LineElement>>>>();
    }
}

impl From<symbol::BlockElement> for BlockElement {
    fn from(value: symbol::BlockElement) -> Self {
        BlockElement::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<symbol::BlockElement>>> for BlockElement {
    fn from(value: Arc<RwLock<symbol::BlockElement>>) -> Self {
        BlockElement { inner: value }
    }
}

#[derive(uniffi::Object)]
pub struct LineElement {
    inner: Arc<RwLock<symbol::LineElement>>,
}

#[uniffi::export]
impl LineElement {
    fn get_dash_array(&self) -> Vec<f64> {
        self.inner.read().dash_array.clone()
    }

    fn get_dash_offset(&self) -> f64 {
        self.inner.read().dash_offset
    }

    fn get_fill(&self) -> Option<Fill> {
        self.inner.read().fill.as_ref().map(|fill| Fill::from(fill))
    }

    fn get_line_cap(&self) -> LineCap {
        LineCap::from(self.inner.read().line_cap)
    }

    fn get_line_join(&self) -> LineJoin {
        LineJoin::from(self.inner.read().line_join)
    }

    fn get_stroke(&self) -> Option<Stroke> {
        self.inner
            .read()
            .stroke
            .as_ref()
            .map(|stroke| Stroke::from(stroke))
    }

    fn get_stroke_width(&self) -> f64 {
        self.inner.read().stroke_width
    }

    fn get_width(&self) -> f64 {
        self.inner.read().width
    }

    fn set_dash_array(&self, dash_array: Vec<f64>) {
        self.inner.write().dash_array = dash_array;
    }

    fn set_dash_offset(&self, dash_offset: f64) {
        self.inner.write().dash_offset = dash_offset;
    }

    fn set_fill(&self, fill: Option<Fill>) {
        self.inner.write().fill = fill.map(|fill| fill.into());
    }

    fn set_line_cap(&self, line_cap: LineCap) {
        self.inner.write().line_cap = line_cap.into();
    }

    fn set_line_join(&self, line_join: LineJoin) {
        self.inner.write().line_join = line_join.into();
    }

    fn set_stroke(&self, stroke: Option<Stroke>) {
        self.inner.write().stroke = stroke.map(|stroke| stroke.into());
    }

    fn set_stroke_width(&self, stroke_width: f64) {
        self.inner.write().stroke_width = stroke_width;
    }

    fn set_width(&self, width: f64) {
        self.inner.write().width = width;
    }
}

impl From<symbol::LineElement> for LineElement {
    fn from(value: symbol::LineElement) -> Self {
        LineElement::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<symbol::LineElement>>> for LineElement {
    fn from(value: Arc<RwLock<symbol::LineElement>>) -> Self {
        LineElement { inner: value }
    }
}

#[derive(uniffi::Object)]
pub struct PointElement {
    inner: Arc<RwLock<symbol::PointElement>>,
}

#[uniffi::export]
impl PointElement {
    fn get_pattern(&self) -> Pattern {
        Pattern::from(&self.inner.read().pattern)
    }

    fn set_pattern(&self, pattern: Pattern) {
        self.inner.write().pattern = pattern.into();
    }
}

impl From<symbol::PointElement> for PointElement {
    fn from(value: symbol::PointElement) -> Self {
        PointElement::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<symbol::PointElement>>> for PointElement {
    fn from(value: Arc<RwLock<symbol::PointElement>>) -> Self {
        PointElement { inner: value }
    }
}
