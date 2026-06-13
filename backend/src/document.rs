use std::sync::Arc;

use aict::FactoryBuilder;
use parking_lot::RwLock;

use crate::{CoreDocument, CoreLayer, Document, Layer};

#[uniffi::export]
impl Document {
    fn get_height(&self) -> u16 {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).size.1
        }
    }

    fn get_layer(&self, id: u64) -> Option<Arc<Layer>> {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr)
                .layers
                .get(&id)
                .map(|layer| Arc::new(Layer::from((id, layer))))
        }
    }

    fn get_layers(&self) -> Vec<Arc<Layer>> {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr)
                .layers
                .iter()
                .map(|(id, layer)| Arc::new(Layer::from((*id, layer))))
                .collect::<Vec<Arc<Layer>>>()
        }
    }

    fn get_name(&self) -> String {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).name.clone()
        }
    }

    fn get_width(&self) -> u16 {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).size.0
        }
    }

    fn new_layer_raster(&self) -> Option<u64> {
        self.new_layer(true)
    }

    fn new_layer_vector(&self) -> Option<u64> {
        self.new_layer(false)
    }

    fn remove_layer(&self, id: u64) -> bool {
        self.layer_id_factory.write().remove(id);

        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).layers.swap_remove(&id).is_some()
        }
    }

    fn set_height(&self, height: u16) {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).size.1 = height;
            // TODO: resize raster layers
        }
    }

    fn set_name(&self, name: String) {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).name = name;
        }
    }

    fn set_width(&self, width: u16) {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).size.0 = width;
            // TODO: resize raster layers
        }
    }
}

impl From<&CoreDocument> for Document {
    fn from(value: &CoreDocument) -> Self {
        let layer_id_factory = FactoryBuilder::new().rewind(true).build();

        Document {
            inner: value as *const CoreDocument as u64,
            layer_id_factory: Arc::new(RwLock::new(layer_id_factory)),
        }
    }
}

impl Document {
    fn new_layer(&self, is_raster: bool) -> Option<u64> {
        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            if (*ptr).layers.len() >= u64::MAX as usize {
                return None;
            }
        }

        let Ok(id) = self.layer_id_factory.write().next() else {
            return None;
        };

        let layer = if is_raster {
            CoreLayer::new_raster(id, self.get_width(), self.get_height())
        } else {
            CoreLayer::new_vector(id)
        };

        unsafe {
            let ptr = self.inner as *mut CoreDocument;
            (*ptr).layers.insert(id, layer);
        }
        Some(id)
    }
}
