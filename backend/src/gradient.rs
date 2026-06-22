use mapress_core::raster::gradient::GradientFormula as CoreGradientFormula;

#[derive(uniffi::Enum)]
pub enum GradientFormula {
    Linear,
}

impl Into<CoreGradientFormula> for GradientFormula {
    fn into(self) -> CoreGradientFormula {
        match self {
            GradientFormula::Linear => CoreGradientFormula::Linear,
        }
    }
}
