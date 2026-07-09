use mapress_core::primitives;

// #[derive(uniffi::Record)]
// pub struct Point {
//     x: f64,
//     y: f64,
// }

// impl From<primitives::Point> for Point {
//     fn from(value: primitives::Point) -> Self {
//         Point::from(&value)
//     }
// }

// impl From<&primitives::Point> for Point {
//     fn from(value: &primitives::Point) -> Self {
//         Point {
//             x: value.x(),
//             y: value.y(),
//         }
//     }
// }

// impl Into<primitives::Point> for Point {
//     fn into(self) -> primitives::Point {
//         primitives::Point::new(self.x, self.y)
//     }
// }

#[derive(uniffi::Record)]
pub struct Rect {
    x: f64,
    y: f64,
    width: f64,
    height: f64,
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

// impl Into<primitives::Rect> for Rect {
//     fn into(self) -> primitives::Rect {
//         primitives::Rect::new(
//             primitives::Point::new(self.x, self.y),
//             primitives::Point::new(self.x + self.width, self.y + self.height),
//         )
//     }
// }
