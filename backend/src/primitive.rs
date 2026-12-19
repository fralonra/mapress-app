use mapress_core::primitives;

#[derive(uniffi::Record)]
pub struct Point {
    pub x: f64,
    pub y: f64,
}

impl From<primitives::Point> for Point {
    fn from(value: primitives::Point) -> Self {
        Point::from(&value)
    }
}

impl From<&primitives::Point> for Point {
    fn from(value: &primitives::Point) -> Self {
        Point {
            x: value.x(),
            y: value.y(),
        }
    }
}

impl From<Point> for primitives::Point {
    fn from(value: Point) -> primitives::Point {
        primitives::Point::new(value.x, value.y)
    }
}

#[derive(uniffi::Record)]
pub struct Rect {
    x: f64,
    y: f64,
    pub width: f64,
    pub height: f64,
}

impl From<primitives::Rect> for Rect {
    fn from(value: primitives::Rect) -> Self {
        Rect::from(&value)
    }
}

impl From<&primitives::Rect> for Rect {
    fn from(value: &primitives::Rect) -> Self {
        Rect {
            x: value.min().x,
            y: value.min().y,
            width: value.width(),
            height: value.height(),
        }
    }
}

impl From<Rect> for primitives::Rect {
    fn from(value: Rect) -> primitives::Rect {
        primitives::Rect::new(
            primitives::Point::new(value.x, value.y),
            primitives::Point::new(value.x + value.width, value.y + value.height),
        )
    }
}
