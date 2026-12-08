use mapress_core::{primitives, styles::pattern};

use crate::color::Color;

#[derive(uniffi::Enum)]
pub enum Pattern {
    Circle {
        radius: f64,
        color: Color,
    },
    Svg {
        source: String,
        x: f64,
        y: f64,
        width: f64,
        height: f64,
    },
}

impl From<pattern::Pattern> for Pattern {
    fn from(value: pattern::Pattern) -> Self {
        match value {
            pattern::Pattern::Circle { radius, color } => Pattern::Circle {
                radius,
                color: Color::from(color),
            },
            pattern::Pattern::Svg {
                source,
                pivot,
                width,
                height,
            } => Pattern::Svg {
                source,
                x: pivot.x(),
                y: pivot.y(),
                width,
                height,
            },
            _ => unimplemented!(),
        }
    }
}

impl From<&pattern::Pattern> for Pattern {
    fn from(value: &pattern::Pattern) -> Self {
        match value {
            pattern::Pattern::Circle { radius, color } => Pattern::Circle {
                radius: *radius,
                color: Color::from(color),
            },
            pattern::Pattern::Svg {
                source,
                pivot,
                width,
                height,
            } => Pattern::Svg {
                source: source.clone(),
                x: pivot.x(),
                y: pivot.y(),
                width: *width,
                height: *height,
            },
            _ => unimplemented!(),
        }
    }
}

impl From<Pattern> for pattern::Pattern {
    fn from(value: Pattern) -> pattern::Pattern {
        match value {
            Pattern::Circle { radius, color } => pattern::Pattern::Circle {
                radius,
                color: color.into(),
            },
            Pattern::Svg {
                source,
                x,
                y,
                width,
                height,
            } => pattern::Pattern::Svg {
                source,
                pivot: primitives::Point::new(x, y),
                width,
                height,
            },
        }
    }
}

#[derive(uniffi::Enum)]
pub enum PatternExtendRule {
    Repeat,
    Static,
}

impl From<pattern::PatternExtendRule> for PatternExtendRule {
    fn from(value: pattern::PatternExtendRule) -> PatternExtendRule {
        match value {
            pattern::PatternExtendRule::Repeat => PatternExtendRule::Repeat,
            pattern::PatternExtendRule::Static => PatternExtendRule::Static,
        }
    }
}

impl From<PatternExtendRule> for pattern::PatternExtendRule {
    fn from(value: PatternExtendRule) -> pattern::PatternExtendRule {
        match value {
            PatternExtendRule::Repeat => pattern::PatternExtendRule::Repeat,
            PatternExtendRule::Static => pattern::PatternExtendRule::Static,
        }
    }
}
