use mapress_core::layer::{LayerData, LayerId};

use crate::{CoreLayer, Layer, Palette, VecRaw};

#[uniffi::export]
impl Layer {
    fn get_id(&self) -> u64 {
        self.id
    }

    fn get_name(&self) -> String {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            (*ptr).name.clone()
        }
    }

    fn get_opacity(&self) -> f64 {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            (*ptr).opacity
        }
    }

    fn get_palette(&self) -> Option<String> {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            let LayerData::Raster(data) = &(*ptr).data else {
                return None;
            };

            data.palette.map(|id| id.to_string())
        }
    }

    fn get_raster(&self) -> Option<VecRaw> {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            let LayerData::Raster(data) = &(*ptr).data else {
                return None;
            };

            Some(VecRaw {
                addr: data.data.as_ptr() as u64,
                len: data.data.len() as u64,
            })
        }
    }

    fn get_visible(&self) -> bool {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            (*ptr).visible
        }
    }

    fn is_raster(&self) -> bool {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            (*ptr).is_raster()
        }
    }

    fn is_vector(&self) -> bool {
        unsafe {
            let ptr = self.inner as *const CoreLayer;
            (*ptr).is_vector()
        }
    }

    fn set_name(&self, name: String) {
        unsafe {
            let ptr = self.inner as *mut CoreLayer;
            (*ptr).name = name;
        }
    }

    fn set_opacity(&self, opacity: f64) {
        unsafe {
            let ptr = self.inner as *mut CoreLayer;
            (*ptr).opacity = opacity;
        }
    }

    fn set_palette(&self, palette: &Palette) {
        unsafe {
            let ptr = self.inner as *mut CoreLayer;
            let LayerData::Raster(data) = &mut (*ptr).data else {
                return;
            };

            data.palette = Some(palette.inner.read().id);
        }
    }

    fn set_visible(&self, visible: bool) {
        unsafe {
            let ptr = self.inner as *mut CoreLayer;
            (*ptr).visible = visible;
        }
    }
}

impl From<(LayerId, &CoreLayer)> for Layer {
    fn from((id, value): (LayerId, &CoreLayer)) -> Self {
        Layer {
            id,
            inner: value as *const CoreLayer as u64,
        }
    }
}
