use std::sync::Arc;

use mapress_core::{raster::palette, vector::symbol};

use crate::{errors::Error, io::read_from_yaml_string, palette::Palette, symbol_set::SymbolSet};

#[uniffi::export]
fn builtin_palettes() -> Result<Vec<Arc<Palette>>, Error> {
    Ok(vec![
        Arc::new(Palette::from(read_from_yaml_string::<palette::Palette>(
            include_str!("../builtins/palette_0.yaml"),
        )?)),
        Arc::new(Palette::from(read_from_yaml_string::<palette::Palette>(
            include_str!("../builtins/palette_1.yaml"),
        )?)),
    ])
}

#[uniffi::export]
fn builtin_symbol_sets() -> Result<Vec<Arc<SymbolSet>>, Error> {
    Ok(vec![Arc::new(SymbolSet::from(read_from_yaml_string::<
        symbol::SymbolSet,
    >(include_str!(
        "../builtins/symbol_set_0.yaml"
    ))?))])
}
