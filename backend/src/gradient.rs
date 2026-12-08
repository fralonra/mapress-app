use std::sync::Arc;

use mapress_core::raster::gradient;
use parking_lot::RwLock;

#[derive(uniffi::Enum)]
pub enum GradientFormula {
    Linear,
}

impl From<GradientFormula> for gradient::GradientFormula {
    fn from(value: GradientFormula) -> gradient::GradientFormula {
        match value {
            GradientFormula::Linear => gradient::GradientFormula::Linear,
        }
    }
}

#[derive(uniffi::Object)]
struct Gradient {
    _inner: Arc<RwLock<gradient::Gradient>>,
}
