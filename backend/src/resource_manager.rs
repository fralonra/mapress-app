use std::sync::Arc;

use mapress_core::{resource_manager, vector::mark::ExternalId};
use parking_lot::RwLock;

use crate::{
    errors::Error,
    external::{External, ExternalType},
    primitive::Point,
};

#[derive(uniffi::Object)]
pub struct ResourceManager {
    pub inner: Arc<RwLock<resource_manager::ResourceManager>>,
}

#[uniffi::export]
impl ResourceManager {
    #[uniffi::constructor]
    fn new() -> Self {
        ResourceManager::from(resource_manager::ResourceManager::default())
    }

    fn load_external_image(&self, path: String) -> Result<External, Error> {
        let img = image::open(path)?.to_rgb8();

        let width = img.width();
        let height = img.height();

        let id = ExternalId::new_v4();
        let image = resource_manager::ImageResource {
            width,
            height,
            buffer: Box::new(img.to_vec()),
        };
        self.inner.write().load_external_image(id, image);

        Ok(External {
            id: id.to_string(),
            ty: ExternalType::Image(Point { x: 0.0, y: 0.0 }),
        })
    }
}

impl From<resource_manager::ResourceManager> for ResourceManager {
    fn from(value: resource_manager::ResourceManager) -> Self {
        ResourceManager {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
