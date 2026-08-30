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
        }
    }
}

impl Into<pattern::Pattern> for Pattern {
    fn into(self) -> pattern::Pattern {
        match self {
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

impl Into<pattern::PatternExtendRule> for PatternExtendRule {
    fn into(self) -> pattern::PatternExtendRule {
        match self {
            PatternExtendRule::Repeat => pattern::PatternExtendRule::Repeat,
            PatternExtendRule::Static => pattern::PatternExtendRule::Static,
        }
    }
}
