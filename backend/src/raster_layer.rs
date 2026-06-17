use std::sync::Arc;

use parking_lot::RwLock;
use uuid::Uuid;

use crate::{CoreRasterLayer, RasterLayer};

// #[uniffi::export]
// impl RasterLayer {
//     fn get_palette(&self) -> Option<String> {
//         self.inner.read().palette.map(|id| id.to_string())
//     }

//     fn set_palette(&self, palette_id: String) -> bool {
//         let Ok(id) = Uuid::parse_str(&palette_id) else {
//             return false;
//         };

//         self.inner.write().palette = Some(id);
//         true
//     }
// }

// impl From<CoreRasterLayer> for RasterLayer {
//     fn from(value: CoreRasterLayer) -> Self {
//         RasterLayer {
//             inner: Arc::new(RwLock::new(value)),
//         }
//     }
// }
