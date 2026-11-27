use std::{collections::HashMap, sync::Arc};

use aict::{Factory, FactoryBuilder};
use mapress_core::{
    document,
    layer::{self, LayerData, LayerId},
    primitives,
    vector::mark::{self, ExternalId, ExternalType, Label, LabelPosition, MarkData, MarkId},
};
use parking_lot::RwLock;

use crate::{errors::Error, external::External, layer::Layer, mark::Mark};

#[derive(uniffi::Object)]
pub struct Document {
    pub inner: Arc<RwLock<document::Document>>,
    layer_id_factory: Arc<RwLock<Factory<LayerId>>>,
    mark_id_factory: Arc<RwLock<Factory<MarkId>>>,
    mark_layer_map: Arc<RwLock<HashMap<MarkId, LayerId>>>,
}

#[uniffi::export]
impl Document {
    fn add_layer(&self, index: u64, layer: &Layer) -> Result<(), Error> {
        if self.layer_id_factory.write().take_up(layer.id).is_err() {
            return Err(Error::LayerAlreadyExisted(layer.id));
        }

        if let LayerData::Vector(data) = &layer.inner.read().data {
            for mark_id in data.marks.keys() {
                if self.mark_id_factory.write().take_up(*mark_id).is_err() {
                    return Err(Error::MarkAlreadyExisted(*mark_id));
                }

                if self
                    .mark_layer_map
                    .write()
                    .insert(*mark_id, layer.id)
                    .is_some()
                {
                    return Err(Error::MarkAlreadyExisted(*mark_id));
                }
            }
        };

        if self
            .inner
            .write()
            .layers
            .insert_before(index as usize, layer.id, layer.inner.clone())
            .1
            .is_some()
        {
            unreachable!()
        }

        Ok(())
    }

    fn add_mark(&self, layer_id: LayerId, index: Option<u64>, mark: &Mark) -> Result<(), Error> {
        if self.mark_id_factory.write().take_up(mark.id).is_err() {
            return Err(Error::MarkAlreadyExisted(mark.id));
        }

        if self.mark_layer_map.read().contains_key(&mark.id) {
            return Err(Error::MarkAlreadyExisted(mark.id));
        }

        let document = self.inner.write();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        if data
            .marks
            .insert_before(
                index
                    .map(|index| index as usize)
                    .unwrap_or(data.marks.len()),
                mark.id,
                mark.inner.clone(),
            )
            .1
            .is_some()
        {
            unreachable!()
        }

        self.mark_layer_map.write().insert(mark.id, layer_id);

        Ok(())
    }

    fn get_height(&self) -> u16 {
        self.inner.read().size.1
    }

    fn get_layer(&self, id: LayerId) -> Result<Layer, Error> {
        self.inner
            .read()
            .layers
            .get(&id)
            .map(|layer| Layer::from((id, layer.clone())))
            .ok_or(Error::InvalidLayerId(id))
    }

    fn get_layers(&self) -> Vec<Arc<Layer>> {
        self.inner
            .read()
            .layers
            .iter()
            .map(|(id, layer)| Arc::new(Layer::from((*id, layer.clone()))))
            .collect::<Vec<Arc<Layer>>>()
    }

    fn get_mark(&self, mark_id: MarkId) -> Result<Mark, Error> {
        let mark_layer_map = self.mark_layer_map.read();
        let Some(layer_id) = mark_layer_map.get(&mark_id) else {
            return Err(Error::InvalidMarkId(mark_id));
        };

        let document = self.inner.read();
        let Some(layer) = document.layers.get(layer_id) else {
            return Err(Error::InvalidLayerId(*layer_id));
        };

        let LayerData::Vector(data) = &layer.read().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let mark = data
            .marks
            .get(&mark_id)
            .ok_or(Error::InvalidMarkId(mark_id))?;
        Ok(Mark::from((mark_id, mark.clone())))
    }

    fn get_mark_layer(&self, mark_id: MarkId) -> Option<LayerId> {
        self.mark_layer_map.read().get(&mark_id).copied()
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_next_mark_id(&self) -> Result<MarkId, Error> {
        Ok(self.mark_id_factory.read().sniff()?)
    }

    fn get_width(&self) -> u16 {
        self.inner.read().size.0
    }

    fn move_layer(&self, from: u64, to: u64) -> Result<(), Error> {
        let layers = &mut self.inner.write().layers;

        let from = from as usize;
        if from >= layers.len() {
            return Err(Error::InvalidIndex(from as u64, layers.len() as u64));
        }

        let to = to as usize;
        if to >= layers.len() {
            return Err(Error::InvalidIndex(to as u64, layers.len() as u64));
        }

        layers.move_index(from, to);

        Ok(())
    }

    fn new_layer_raster(&self) -> Result<LayerId, Error> {
        self.new_layer(true)
    }

    fn new_layer_vector(&self) -> Result<LayerId, Error> {
        self.new_layer(false)
    }

    fn new_block(&self, layer_id: LayerId) -> Result<MarkId, Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let id = self.mark_id_factory.write().next()?;
        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_block(
                    id,
                    primitives::Polygon::empty(),
                ))),
            )
            .is_some()
        {
            unreachable!()
        }

        if self.mark_layer_map.write().insert(id, layer_id).is_some() {
            unreachable!()
        }

        Ok(id)
    }

    fn new_external(&self, layer_id: LayerId, external: External) -> Result<MarkId, Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let Ok(external_id) = ExternalId::parse_str(&external.id) else {
            return Err(Error::InvalidUuid(external.id));
        };

        let id = self.mark_id_factory.write().next()?;
        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_external(
                    id,
                    mark::External {
                        id: external_id,
                        ty: external.ty.into(),
                    },
                ))),
            )
            .is_some()
        {
            unreachable!()
        }

        if self.mark_layer_map.write().insert(id, layer_id).is_some() {
            unreachable!()
        }

        Ok(id)
    }

    fn new_label(&self, layer_id: LayerId) -> Result<MarkId, Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let id = self.mark_id_factory.write().next()?;
        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_label(id, Label::default()))),
            )
            .is_some()
        {
            unreachable!()
        }

        if self.mark_layer_map.write().insert(id, layer_id).is_some() {
            unreachable!()
        }

        Ok(id)
    }

    fn new_line(&self, layer_id: LayerId) -> Result<MarkId, Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let id = self.mark_id_factory.write().next()?;
        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_line(
                    id,
                    primitives::Line::empty(),
                ))),
            )
            .is_some()
        {
            unreachable!()
        }

        if self.mark_layer_map.write().insert(id, layer_id).is_some() {
            unreachable!()
        }

        Ok(id)
    }

    fn new_point(&self, layer_id: LayerId) -> Result<MarkId, Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&layer_id) else {
            return Err(Error::InvalidLayerId(layer_id));
        };

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let id = self.mark_id_factory.write().next()?;
        if data
            .marks
            .insert(
                id,
                Arc::new(RwLock::new(mark::Mark::new_point(
                    id,
                    primitives::Point::new(0.0, 0.0),
                ))),
            )
            .is_some()
        {
            unreachable!()
        }

        if self.mark_layer_map.write().insert(id, layer_id).is_some() {
            unreachable!()
        }

        Ok(id)
    }

    fn remove_layer(&self, id: LayerId) -> Result<(), Error> {
        let document = self.inner.read();
        let Some(layer) = document.layers.get(&id) else {
            return Err(Error::InvalidLayerId(id));
        };

        if let LayerData::Vector(data) = &layer.read().data {
            for mark_id in data.marks.keys() {
                self.mark_id_factory.write().remove(*mark_id);
                self.mark_layer_map.write().remove(mark_id);
            }
        };
        drop(document);

        self.layer_id_factory.write().remove(id);
        self.inner
            .write()
            .layers
            .shift_remove(&id)
            .map(|_| ())
            .ok_or(Error::InvalidLayerId(id))
    }

    fn remove_mark(&self, id: MarkId) -> Result<u64, Error> {
        let mark_layer_map = self.mark_layer_map.read();
        let Some(layer_id) = mark_layer_map.get(&id) else {
            return Err(Error::InvalidMarkId(id));
        };

        let document = self.inner.read();
        let Some(layer) = document.layers.get(layer_id) else {
            return Err(Error::InvalidLayerId(*layer_id));
        };
        drop(mark_layer_map);

        let LayerData::Vector(data) = &mut layer.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        self.mark_id_factory.write().remove(id);
        self.mark_layer_map.write().remove(&id);

        let Some(index) = data.marks.get_index_of(&id) else {
            return Err(Error::InvalidMarkId(id));
        };
        data.marks
            .shift_remove(&id)
            .map(|_| ())
            .ok_or(Error::InvalidMarkId(id))?;

        Ok(index as u64)
    }

    fn resize(&self, width: u16, height: u16, offset_x: i32, offset_y: i32) {
        let mut document = self.inner.write();
        let original_width = document.size.0 as usize;
        let original_height = document.size.1 as usize;

        document.size = (width, height);

        let width = width as usize;
        let height = height as usize;
        let offset_x = offset_x.clamp(-(width as i32), width as i32);
        let offset_y = offset_y.clamp(-(height as i32), height as i32);

        for layer in document.layers.values() {
            match &mut layer.write().data {
                LayerData::Raster(raster) => {
                    let mut data = vec![0.0; width * height];
                    for y in 0..height {
                        let src_y = -offset_y + y as i32;
                        if src_y < 0 || src_y >= original_height as i32 {
                            continue;
                        }

                        let src_y = src_y as usize;

                        let x_start = offset_x.max(0) as usize;
                        let x_end = (offset_x + width as i32).min(original_width as i32) as usize;

                        let src_x_start = (-offset_x).max(0) as usize;
                        let src_x_end =
                            (-offset_x + width as i32).min(original_width as i32) as usize;

                        let x_range = (x_end - x_start).min(src_x_end - src_x_start);

                        let x_start = y * width + x_start;
                        let src_x_start = src_y * original_width + src_x_start;
                        data[x_start..x_start + x_range]
                            .clone_from_slice(&raster.data[src_x_start..src_x_start + x_range]);
                    }

                    raster.data = data;
                }
                LayerData::Vector(vector) => {
                    for mark in vector.marks.values_mut() {
                        let mut mark = mark.write();

                        match &mut mark.data {
                            MarkData::Block { geo, .. } => {
                                geo.exterior_mut(|path| {
                                    path.coords_mut().for_each(|coord| {
                                        coord.x += offset_x as f64;
                                        coord.y += offset_y as f64;
                                    });
                                });
                                geo.interiors_mut(|paths| {
                                    paths.iter_mut().for_each(|path| {
                                        path.coords_mut().for_each(|coord| {
                                            coord.x += offset_x as f64;
                                            coord.y += offset_y as f64;
                                        });
                                    });
                                });
                            }
                            MarkData::External(external) => match external.ty {
                                ExternalType::Image(mut point) => {
                                    point.set_x(point.x() + offset_x as f64);
                                    point.set_y(point.y() + offset_y as f64);
                                }
                            },
                            MarkData::Label(label) => {
                                let mut label = label.write();

                                match &mut label.position {
                                    LabelPosition::Follow((path, _)) => {
                                        path.coords_mut().for_each(|coord| {
                                            coord.x += offset_x as f64;
                                            coord.y += offset_y as f64;
                                        });
                                    }
                                    LabelPosition::Static(point) => {
                                        point.set_x(point.x() + offset_x as f64);
                                        point.set_y(point.y() + offset_y as f64);
                                    }
                                    _ => {}
                                }
                            }
                            MarkData::Line { geo, .. } => {
                                geo.coords_mut().for_each(|coord| {
                                    coord.x += offset_x as f64;
                                    coord.y += offset_y as f64;
                                });
                            }
                            MarkData::Point { geo, .. } => {
                                geo.set_x(geo.x() + offset_x as f64);
                                geo.set_y(geo.y() + offset_y as f64);
                            }
                        }
                    }
                }
            }
        }
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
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
    fn new_layer(&self, is_raster: bool) -> Result<LayerId, Error> {
        if self.inner.read().layers.len() >= LayerId::MAX as usize {
            return Err(Error::LayerLimitReached);
        }

        let id = self.layer_id_factory.write().next()?;

        let layer = if is_raster {
            layer::Layer::new_raster(id, self.get_width(), self.get_height())
        } else {
            layer::Layer::new_vector(id)
        };

        self.inner
            .write()
            .layers
            .insert(id, Arc::new(RwLock::new(layer)));

        Ok(id)
    }
}
