use std::sync::Arc;

use mapress_core::{
    layer::{self, LayerData, LayerId},
    raster::palette::PaletteId,
    vector::mark::MarkId,
};
use parking_lot::RwLock;

use crate::{VecRaw, errors::Error, mark::Mark};

#[derive(uniffi::Object)]
pub struct Layer {
    pub id: LayerId,
    pub inner: Arc<RwLock<layer::Layer>>,
}

#[uniffi::export]
impl Layer {
    fn get_id(&self) -> LayerId {
        self.id
    }

    fn get_mark(&self, mark_id: MarkId) -> Result<Mark, Error> {
        let LayerData::Vector(data) = &self.inner.read().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let mark = data
            .marks
            .get(&mark_id)
            .ok_or(Error::InvalidMarkId(mark_id))?;
        Ok(Mark::from((mark_id, mark.clone())))
    }

    fn get_marks(&self) -> Result<Vec<Arc<Mark>>, Error> {
        let LayerData::Vector(data) = &self.inner.read().data else {
            return Err(Error::UnmatchedLayerType);
        };

        Ok(data
            .marks
            .iter()
            .map(|(id, mark)| Arc::new(Mark::from((*id, mark.clone()))))
            .collect::<Vec<Arc<Mark>>>())
    }

    fn get_name(&self) -> String {
        self.inner.read().name.clone()
    }

    fn get_opacity(&self) -> f64 {
        self.inner.read().opacity
    }

    fn get_palette(&self) -> Result<Option<String>, Error> {
        let LayerData::Raster(data) = &self.inner.read().data else {
            return Err(Error::UnmatchedLayerType);
        };

        Ok(data.palette.map(|id| id.to_string()))
    }

    fn get_raster(&self) -> Result<VecRaw, Error> {
        let LayerData::Raster(data) = &self.inner.read().data else {
            return Err(Error::UnmatchedLayerType);
        };

        Ok(VecRaw {
            addr: data.data.as_ptr() as u64,
            len: data.data.len() as u64,
        })
    }

    fn get_visible(&self) -> bool {
        self.inner.read().visible
    }

    fn is_raster(&self) -> bool {
        self.inner.read().is_raster()
    }

    fn is_vector(&self) -> bool {
        self.inner.read().is_vector()
    }

    fn move_mark(&self, from: u64, to: u64) -> Result<(), Error> {
        let LayerData::Vector(data) = &mut self.inner.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let marks = &mut data.marks;

        let from = from as usize;
        if from >= marks.len() {
            return Err(Error::InvalidIndex(from as u64, marks.len() as u64));
        }

        let to = to as usize;
        if to >= marks.len() {
            return Err(Error::InvalidIndex(to as u64, marks.len() as u64));
        }

        marks.move_index(from, to);

        Ok(())
    }

    fn set_name(&self, name: String) {
        self.inner.write().name = name;
    }

    fn set_opacity(&self, opacity: f64) {
        self.inner.write().opacity = opacity;
    }

    fn set_palette(&self, palette_id: String) -> Result<(), Error> {
        let LayerData::Raster(data) = &mut self.inner.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        let Ok(palette_id) = PaletteId::parse_str(&palette_id) else {
            return Err(Error::InvalidUuid(palette_id));
        };

        data.palette = Some(palette_id);
        Ok(())
    }

    fn set_raster(&self, raster: &[f64]) -> Result<(), Error> {
        let LayerData::Raster(data) = &mut self.inner.write().data else {
            return Err(Error::UnmatchedLayerType);
        };

        if data.data.len() != raster.len() {
            return Err(Error::InvalidDataLength(
                raster.len() as u64,
                data.data.len() as u64,
            ));
        }

        data.data = raster.to_owned();
        Ok(())
    }

    fn set_visible(&self, visible: bool) {
        self.inner.write().visible = visible;
    }
}

impl From<(LayerId, layer::Layer)> for Layer {
    fn from((id, value): (LayerId, layer::Layer)) -> Self {
        Layer::from((id, Arc::new(RwLock::new(value))))
    }
}

impl From<(LayerId, Arc<RwLock<layer::Layer>>)> for Layer {
    fn from((id, value): (LayerId, Arc<RwLock<layer::Layer>>)) -> Self {
        Layer { id, inner: value }
    }
}
