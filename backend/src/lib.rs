mod backend;
mod color;
mod document;
mod errors;
mod gradient;
mod layer;
mod palette;
mod project;
// mod raster_layer;
mod resources;
mod symbol_set;
// mod vector_layer;

use std::sync::Arc;

use aict::Factory;
use mapress_backend_skia::SkiaBackend;
use mapress_cartographer::{cartographer::Cartographer, resources::Resources as CoreResources};
use mapress_core::{
    document::Document as CoreDocument,
    layer::{
        Layer as CoreLayer, LayerId, RasterLayer as CoreRasterLayer, VectorLayer as CoreVectorLayer,
    },
    project::Project as CoreProject,
    vector::symbol::SymbolSet as CoreSymbolSet,
};
use mapress_mpp::read_from_file;
use mapress_raster::{
    gradient::Gradient as CoreGradient,
    palette::{Palette as CorePalette, PaletteStop as CorePaletteStop},
};
use parking_lot::RwLock;

use crate::errors::Error;

#[derive(uniffi::Object)]
struct Document {
    inner: u64,
    layer_id_factory: Arc<RwLock<Factory<LayerId>>>,
}

#[derive(uniffi::Object)]
struct Layer {
    id: LayerId,
    inner: u64,
}

#[derive(uniffi::Record)]
struct Color {
    r: u8,
    g: u8,
    b: u8,
    a: u8,
}

#[derive(uniffi::Object)]
struct Gradient {
    inner: Arc<RwLock<CoreGradient>>,
}

#[derive(uniffi::Object)]
struct Palette {
    inner: Arc<RwLock<CorePalette>>,
}

#[uniffi::export]
impl Palette {
    #[uniffi::constructor]
    fn new() -> Self {
        Palette::from(CorePalette::default())
    }
}

#[derive(uniffi::Object)]
struct PaletteStop {
    inner: Arc<RwLock<CorePaletteStop>>,
}

#[derive(uniffi::Object)]
struct Project {
    inner: Arc<RwLock<CoreProject>>,
}

#[uniffi::export]
impl Project {
    #[uniffi::constructor]
    fn new() -> Self {
        Project::from(CoreProject::default())
    }
}

// #[derive(uniffi::Object)]
// struct RasterLayer {
//     inner: Arc<RwLock<CoreRasterLayer>>,
// }

#[derive(uniffi::Object)]
struct Resources {
    inner: Arc<RwLock<CoreResources>>,
}

#[uniffi::export]
impl Resources {
    #[uniffi::constructor]
    fn new() -> Self {
        Resources::from(CoreResources::default())
    }
}

#[derive(uniffi::Object)]
struct RustBackend {
    inner: Arc<RwLock<Cartographer<SkiaBackend>>>,
}

#[uniffi::export]
impl RustBackend {
    #[uniffi::constructor]
    fn new(width: i32, height: i32) -> Self {
        let backend = SkiaBackend::new(width, height);
        let inner = Cartographer::new(backend);
        let inner = Arc::new(RwLock::new(inner));

        RustBackend { inner }
    }
}

#[derive(uniffi::Object)]
struct SymbolSet {
    inner: Arc<RwLock<CoreSymbolSet>>,
}

#[uniffi::export]
impl SymbolSet {
    #[uniffi::constructor]
    fn new() -> Self {
        SymbolSet::from(CoreSymbolSet::default())
    }
}

#[derive(uniffi::Record)]
struct VecRaw {
    addr: u64,
    len: u64,
}

// #[derive(uniffi::Object)]
// struct VectorLayer {
//     inner: Arc<RwLock<CoreVectorLayer>>,
// }

#[uniffi::export]
fn load_palette(path: String) -> Result<Palette, Error> {
    match read_from_file::<_, CorePalette>(&path) {
        Ok(data) => Ok(Palette::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}

#[uniffi::export]
fn load_project(path: String) -> Result<Project, Error> {
    match read_from_file::<_, CoreProject>(&path) {
        Ok(data) => Ok(Project::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}

uniffi::setup_scaffolding!();
