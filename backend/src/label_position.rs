use mapress_core::{
    primitives,
    vector::mark::{self, LabelAlign},
};

use crate::primitive::Point;

#[derive(uniffi::Record)]
pub struct LabelFollowConfig {
    path: Vec<Point>,
    rotate: bool,
}

#[derive(uniffi::Enum)]
pub enum LabelPosition {
    AlignCenter,
    AlignLeft(f64),
    AlignTop(f64),
    AlignRight(f64),
    AlignBottom(f64),
    Follow(LabelFollowConfig),
    Static(Point),
}

impl From<&mark::LabelPosition> for LabelPosition {
    fn from(value: &mark::LabelPosition) -> LabelPosition {
        match value {
            mark::LabelPosition::Align(align) => match align {
                LabelAlign::Center => LabelPosition::AlignCenter,
                LabelAlign::Left(margin) => LabelPosition::AlignLeft(*margin),
                LabelAlign::Top(margin) => LabelPosition::AlignTop(*margin),
                LabelAlign::Right(margin) => LabelPosition::AlignRight(*margin),
                LabelAlign::Bottom(margin) => LabelPosition::AlignBottom(*margin),
            },
            mark::LabelPosition::Follow((path, rotate)) => {
                LabelPosition::Follow(LabelFollowConfig {
                    path: path
                        .0
                        .iter()
                        .map(|coord| Point {
                            x: coord.x,
                            y: coord.y,
                        })
                        .collect::<Vec<Point>>(),
                    rotate: *rotate,
                })
            }
            mark::LabelPosition::Static(point) => LabelPosition::Static(Point::from(point)),
        }
    }
}

impl From<LabelPosition> for mark::LabelPosition {
    fn from(value: LabelPosition) -> mark::LabelPosition {
        match value {
            LabelPosition::AlignCenter => mark::LabelPosition::Align(LabelAlign::Center),
            LabelPosition::AlignLeft(margin) => {
                mark::LabelPosition::Align(LabelAlign::Left(margin))
            }
            LabelPosition::AlignTop(margin) => mark::LabelPosition::Align(LabelAlign::Top(margin)),
            LabelPosition::AlignRight(margin) => {
                mark::LabelPosition::Align(LabelAlign::Right(margin))
            }
            LabelPosition::AlignBottom(margin) => {
                mark::LabelPosition::Align(LabelAlign::Bottom(margin))
            }
            LabelPosition::Follow(config) => mark::LabelPosition::Follow((
                primitives::Line::from(
                    config
                        .path
                        .into_iter()
                        .map(|point| (point.x, point.y))
                        .collect::<Vec<(f64, f64)>>(),
                ),
                config.rotate,
            )),
            LabelPosition::Static(point) => mark::LabelPosition::Static(point.into()),
        }
    }
}
