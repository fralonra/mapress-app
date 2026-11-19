mod backend;
mod builtins;
mod color;
mod document;
mod element;
mod errors;
mod external;
mod fill;
mod font;
mod gradient;
mod hit_test;
mod io;
mod label;
mod label_position;
mod label_style;
mod layer;
mod line;
mod mark;
mod palette;
mod pattern;
mod primitive;
mod project;
mod resources;
mod stroke;
mod symbol;
mod symbol_set;

#[derive(uniffi::Record)]
struct VecRaw {
    addr: u64,
    len: u64,
}

uniffi::setup_scaffolding!();
