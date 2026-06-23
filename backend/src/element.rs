use std::sync::Arc;

use parking_lot::RwLock;

use crate::{
    BlockElement, CoreBlockElement, CoreLineElement, CorePointElement, LineElement, PointElement,
    fill::Fill,
    pattern::{Pattern, PatternExtendRule},
    stroke::Stroke,
};

#[uniffi::export]
impl BlockElement {
    fn get_extend_rule(&self) -> PatternExtendRule {
        PatternExtendRule::from(self.inner.read().extend_rule)
    }

    fn get_fill(&self) -> Option<Fill> {
        self.inner.read().fill.as_ref().map(|fill| Fill::from(fill))
    }

    fn set_extend_rule(&self, rule: PatternExtendRule) {
        self.inner.write().extend_rule = rule.into();
    }

    fn set_fill(&self, fill: Option<Fill>) {
        self.inner.write().fill = fill.map(|fill| fill.into());
    }
}

impl From<CoreBlockElement> for BlockElement {
    fn from(value: CoreBlockElement) -> Self {
        BlockElement {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}

impl From<Arc<RwLock<CoreBlockElement>>> for BlockElement {
    fn from(value: Arc<RwLock<CoreBlockElement>>) -> Self {
        BlockElement { inner: value }
    }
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

impl From<CoreLineElement> for LineElement {
    fn from(value: CoreLineElement) -> Self {
        LineElement {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}

impl From<Arc<RwLock<CoreLineElement>>> for LineElement {
    fn from(value: Arc<RwLock<CoreLineElement>>) -> Self {
        LineElement { inner: value }
    }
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

impl From<CorePointElement> for PointElement {
    fn from(value: CorePointElement) -> Self {
        PointElement {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}

impl From<Arc<RwLock<CorePointElement>>> for PointElement {
    fn from(value: Arc<RwLock<CorePointElement>>) -> Self {
        PointElement { inner: value }
    }
}
