use mapress_cartographer::hit_test;
use mapress_core::vector::mark::MarkId;

use crate::primitive::Rect;

#[derive(uniffi::Record)]
pub struct HitTestResult {
    mark: MarkId,
    bounds: Rect,
}

impl From<hit_test::HitTestResult> for HitTestResult {
    fn from(value: hit_test::HitTestResult) -> Self {
        HitTestResult::from(&value)
    }
}

impl From<&hit_test::HitTestResult> for HitTestResult {
    fn from(value: &hit_test::HitTestResult) -> Self {
        HitTestResult {
            mark: value.mark,
            bounds: Rect::from(value.bounds),
        }
    }
}
