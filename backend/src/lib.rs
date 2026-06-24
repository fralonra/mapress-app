mod backend;
mod color;
mod document;
mod element;
mod errors;
mod fill;
mod gradient;
mod io;
mod layer;
mod palette;
mod pattern;
mod project;
mod resources;
mod stroke;
mod symbol;
mod symbol_set;

use std::sync::Arc;

use aict::Factory;
use mapress_backend_skia::SkiaBackend;
use mapress_cartographer::{cartographer::Cartographer, resources::Resources as CoreResources};
use mapress_core::{
    document::Document as CoreDocument,
    layer::{Layer as CoreLayer, LayerId},
    project::Project as CoreProject,
    raster::{
        gradient::Gradient as CoreGradient,
        palette::{Palette as CorePalette, PaletteStop as CorePaletteStop},
    },
    vector::symbol::{
        BlockElement as CoreBlockElement, LineElement as CoreLineElement,
        PointElement as CorePointElement, Symbol as CoreSymbol, SymbolId,
        SymbolSet as CoreSymbolSet,
    },
};
use mapress_mpp::read_from_file;
use parking_lot::RwLock;

use crate::{errors::Error, io::read_from_yaml};

#[derive(uniffi::Object)]
struct BlockElement {
    inner: Arc<RwLock<CoreBlockElement>>,
}

#[uniffi::export]
impl BlockElement {
    #[uniffi::constructor]
    fn new() -> Self {
        BlockElement::from(CoreBlockElement::default())
    }
}

#[derive(uniffi::Record)]
struct Color {
    r: u8,
    g: u8,
    b: u8,
    a: u8,
}

#[derive(uniffi::Object)]
struct Document {
    inner: Arc<RwLock<CoreDocument>>,
    layer_id_factory: Arc<RwLock<Factory<LayerId>>>,
}

#[derive(uniffi::Object)]
struct Gradient {
    inner: Arc<RwLock<CoreGradient>>,
}

#[derive(uniffi::Object)]
struct Layer {
    id: LayerId,
    inner: Arc<RwLock<CoreLayer>>,
}

#[derive(uniffi::Object)]
struct LineElement {
    inner: Arc<RwLock<CoreLineElement>>,
}

#[uniffi::export]
impl LineElement {
    #[uniffi::constructor]
    fn new() -> Self {
        LineElement::from(CoreLineElement::default())
    }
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
    inner: Arc<CorePaletteStop>,
}

#[derive(uniffi::Object)]
struct PointElement {
    inner: Arc<RwLock<CorePointElement>>,
}

#[uniffi::export]
impl PointElement {
    #[uniffi::constructor]
    fn new() -> Self {
        PointElement::from(CorePointElement::default())
    }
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
struct Symbol {
    id: SymbolId,
    inner: Arc<RwLock<CoreSymbol>>,
}

#[derive(uniffi::Object)]
struct SymbolSet {
    inner: Arc<RwLock<CoreSymbolSet>>,
    symbol_id_factory: Arc<RwLock<Factory<SymbolId>>>,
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

#[uniffi::export]
fn load_palette(path: String) -> Result<Palette, Error> {
    match read_from_yaml::<_, CorePalette>(&path) {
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

#[uniffi::export]
fn load_symbol_set(path: String) -> Result<SymbolSet, Error> {
    match read_from_yaml::<_, CoreSymbolSet>(&path) {
        Ok(data) => Ok(SymbolSet::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}

uniffi::setup_scaffolding!();
