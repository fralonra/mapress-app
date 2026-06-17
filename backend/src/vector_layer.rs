use std::sync::Arc;

use parking_lot::RwLock;

use crate::{CoreVectorLayer, VectorLayer};

// #[uniffi::export]
// impl VectorLayer {}

impl From<CoreVectorLayer> for VectorLayer {
    fn from(value: CoreVectorLayer) -> Self {
        VectorLayer {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
