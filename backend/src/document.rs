use std::{collections::HashMap, sync::Arc};

use aict::{Factory, FactoryBuilder};
use mapress_core::{
    document, layer,
    layer::{LayerData, LayerId},
    primitives::Point,
    vector::mark::{self, MarkId},
};
use parking_lot::RwLock;

use crate::{layer::Layer, mark::Mark};

#[derive(uniffi::Object)]
pub struct Document {
    pub inner: Arc<RwLock<document::Document>>,
    layer_id_factory: Arc<RwLock<Factory<LayerId>>>,
    mark_id_factory: Arc<RwLock<Factory<MarkId>>>,
    mark_layer_map: Arc<RwLock<HashMap<MarkId, LayerId>>>,
}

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

    fn get_mark(&self, mark_id: MarkId) -> Option<Arc<Mark>> {
        let mark_layer_map = self.mark_layer_map.read();
        let Some(layer_id) = mark_layer_map.get(&mark_id) else {
            return None;
        };

        let document = self.inner.read();
        let Some(layer) = document.layers.get(layer_id) else {
            return None;
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return None;
        };

        data.marks
            .get(&mark_id)
            .map(|mark| Arc::new(Mark::from(mark.clone())))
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

    fn new_point(&self, layer_id: LayerId) -> Option<u64> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return None;
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return None;
        };

        let Ok(id) = self.mark_id_factory.write().next() else {
            return None;
        };

        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_point(id, Point::new(0.0, 0.0)))),
            )
            .is_some()
        {
            unreachable!()
        }

        Some(id)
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

impl From<document::Document> for Document {
    fn from(value: document::Document) -> Self {
        Self::from(Arc::new(RwLock::new(value)))
    }
}

impl From<Arc<RwLock<document::Document>>> for Document {
    fn from(value: Arc<RwLock<document::Document>>) -> Self {
        let mut layer_id_factory = FactoryBuilder::new().rewind(true).build();
        layer_id_factory
            .consume(value.read().layers.keys().map(|id| *id))
            .expect("This should never panic");

        let mark_layer_ids = value
            .read()
            .layers
            .iter()
            .filter(|(_, layer)| layer.read().is_vector())
            .map(|(layer_id, layer)| match &layer.read().data {
                LayerData::Vector(data) => data
                    .marks
                    .keys()
                    .map(|id| (*id, *layer_id))
                    .collect::<Vec<(MarkId, LayerId)>>(),
                LayerData::Raster(_) => unreachable!(),
            })
            .flatten()
            .collect::<Vec<(MarkId, LayerId)>>();
        let mut mark_id_factory = FactoryBuilder::new().rewind(true).build();
        mark_id_factory
            .consume(mark_layer_ids.iter().map(|(id, _)| *id))
            .expect("This should never panic");

        let mark_layer_map = mark_layer_ids
            .into_iter()
            .collect::<HashMap<MarkId, LayerId>>();

        Document {
            inner: value,
            layer_id_factory: Arc::new(RwLock::new(layer_id_factory)),
            mark_id_factory: Arc::new(RwLock::new(mark_id_factory)),
            mark_layer_map: Arc::new(RwLock::new(mark_layer_map)),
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
            layer::Layer::new_raster(id, self.get_width(), self.get_height())
        } else {
            layer::Layer::new_vector(id)
        };

        self.inner
            .write()
            .layers
            .insert(id, Arc::new(RwLock::new(layer)));

        Some(id)
    }
}
