use std::sync::Arc;

use aict::FactoryBuilder;
use parking_lot::RwLock;

use crate::{CoreDocument, CoreLayer, Document, Layer};

#[uniffi::export]
impl Document {
    fn get_height(&self) -> u16 {
        self.inner.read().size.1
    }

    fn get_layer(&self, id: u64) -> Option<Arc<Layer>> {
        self.inner
            .read()
            .layers
            .get(&id)
            .map(|layer| Arc::new(Layer::from((id, layer.clone()))))
    }

    fn get_layers(&self) -> Vec<Arc<Layer>> {
        self.inner
            .read()
            .layers
            .iter()
            .map(|(id, layer)| Arc::new(Layer::from((*id, layer.clone()))))
            .collect::<Vec<Arc<Layer>>>()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_width(&self) -> u16 {
        self.inner.read().size.0
    }

    fn new_layer_raster(&self) -> Option<u64> {
        self.new_layer(true)
    }

    fn new_layer_vector(&self) -> Option<u64> {
        self.new_layer(false)
    }

    fn remove_layer(&self, id: u64) -> bool {
        self.layer_id_factory.write().remove(id);

        self.inner.write().layers.swap_remove(&id).is_some()
    }

    fn set_height(&self, height: u16) {
        self.inner.write().size.1 = height;
        // TODO: resize raster layers
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }

    fn set_width(&self, width: u16) {
        self.inner.write().size.0 = width;
        // TODO: resize raster layers
    }
}

impl From<CoreDocument> for Document {
    fn from(value: CoreDocument) -> Self {
        let mut layer_id_factory = FactoryBuilder::new().rewind(true).build();
        layer_id_factory
            .consume(value.layers.keys().map(|id| *id))
            .expect("This should never panic");

        Document {
            inner: Arc::new(RwLock::new(value)),
            layer_id_factory: Arc::new(RwLock::new(layer_id_factory)),
        }
    }
}

impl From<Arc<RwLock<CoreDocument>>> for Document {
    fn from(value: Arc<RwLock<CoreDocument>>) -> Self {
        let mut layer_id_factory = FactoryBuilder::new().rewind(true).build();
        layer_id_factory
            .consume(value.read().layers.keys().map(|id| *id))
            .expect("This should never panic");

        Document {
            inner: value,
            layer_id_factory: Arc::new(RwLock::new(layer_id_factory)),
        }
    }
}

impl Document {
    fn new_layer(&self, is_raster: bool) -> Option<u64> {
        if self.inner.read().layers.len() >= u64::MAX as usize {
            return None;
        }

        let Ok(id) = self.layer_id_factory.write().next() else {
            return None;
        };

        let layer = if is_raster {
            CoreLayer::new_raster(id, self.get_width(), self.get_height())
        } else {
            CoreLayer::new_vector(id)
        };

        self.inner
            .write()
            .layers
            .insert(id, Arc::new(RwLock::new(layer)));

        Some(id)
    }
}
