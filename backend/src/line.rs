use mapress_core::styles::line;

#[derive(uniffi::Enum)]
pub enum LineCap {
    Butt,
    Round,
    Square,
}

impl From<line::LineCap> for LineCap {
    fn from(value: line::LineCap) -> Self {
        match value {
            line::LineCap::Butt => LineCap::Butt,
            line::LineCap::Round => LineCap::Round,
            line::LineCap::Square => LineCap::Square,
        }
    }
}

impl From<LineCap> for line::LineCap {
    fn from(value: LineCap) -> line::LineCap {
        match value {
            LineCap::Butt => line::LineCap::Butt,
            LineCap::Round => line::LineCap::Round,
            LineCap::Square => line::LineCap::Square,
        }
    }
}

#[derive(uniffi::Enum)]
pub enum LineJoin {
    Bevel,
    Miter(f64),
    Round,
}

impl From<line::LineJoin> for LineJoin {
    fn from(value: line::LineJoin) -> Self {
        match value {
            line::LineJoin::Bevel => LineJoin::Bevel,
            line::LineJoin::Miter(limit) => LineJoin::Miter(limit),
            line::LineJoin::Round => LineJoin::Round,
        }
    }
}

impl From<LineJoin> for line::LineJoin {
    fn from(value: LineJoin) -> line::LineJoin {
        match value {
            LineJoin::Bevel => line::LineJoin::Bevel,
            LineJoin::Miter(limit) => line::LineJoin::Miter(limit),
            LineJoin::Round => line::LineJoin::Round,
        }
    }
}
