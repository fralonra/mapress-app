use std::sync::Arc;

use mapress_core::raster::gradient;
use parking_lot::RwLock;

#[derive(uniffi::Enum)]
pub enum GradientFormula {
    Linear,
}

impl Into<gradient::GradientFormula> for GradientFormula {
    fn into(self) -> gradient::GradientFormula {
        match self {
            GradientFormula::Linear => gradient::GradientFormula::Linear,
        }
    }
}

#[derive(uniffi::Object)]
struct Gradient {
    inner: Arc<RwLock<gradient::Gradient>>,
}
