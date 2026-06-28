use mapress_core::primitives;

#[derive(uniffi::Record)]
pub struct Point {
    x: f64,
    y: f64,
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

impl Into<primitives::Point> for Point {
    fn into(self) -> primitives::Point {
        primitives::Point::new(self.x, self.y)
    }
}
