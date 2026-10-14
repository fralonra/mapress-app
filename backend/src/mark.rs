use std::sync::Arc;

use mapress_core::{
    primitives,
    vector::{
        mark::{self, MarkData, MarkId},
        symbol::{SymbolId, SymbolRef, SymbolSetId},
    },
};
use parking_lot::RwLock;

use crate::{errors::Error, external::External, label::Label, primitive::Point};

#[derive(uniffi::Object)]
pub struct Mark {
    pub id: MarkId,
    pub inner: Arc<RwLock<mark::Mark>>,
}

#[uniffi::export]
impl Mark {
    fn add_block_interior(&self, interior: Vec<Point>) -> Result<(), Error> {
        let MarkData::Block { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        geo.interiors_push(primitives::Line::from(
            interior
                .into_iter()
                .map(|point| (point.x, point.y))
                .collect::<Vec<(f64, f64)>>(),
        ));
        Ok(())
    }

    fn add_label(&self, data: Arc<Label>) -> Result<(), Error> {
        match &mut self.inner.write().data {
            MarkData::Block { label, .. } => *label = Some(data.inner.clone()),
            MarkData::Label(_) => {
                return Err(Error::UnmatchedMarkType);
            }
            MarkData::Line { label, .. } => *label = Some(data.inner.clone()),
            MarkData::Point { label, .. } => *label = Some(data.inner.clone()),
            _ => {}
        }

        Ok(())
    }

    fn get_block_exterior(&self) -> Result<Vec<Point>, Error> {
        let MarkData::Block { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(geo
            .exterior()
            .0
            .iter()
            .map(|coord| Point {
                x: coord.x,
                y: coord.y,
            })
            .collect::<Vec<Point>>())
    }

    fn get_block_interior(&self, index: u64) -> Result<Vec<Point>, Error> {
        let MarkData::Block { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        let interiors = geo.interiors();
        if index as usize >= interiors.len() {
            return Err(Error::InvalidIndex(index, interiors.len() as u64));
        }

        Ok(interiors[index as usize]
            .0
            .iter()
            .map(|coord| Point {
                x: coord.x,
                y: coord.y,
            })
            .collect::<Vec<Point>>())
    }

    fn get_block_interior_count(&self) -> Result<u64, Error> {
        let MarkData::Block { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(geo.interiors().len() as u64)
    }

    fn get_block_interiors(&self) -> Result<Vec<Vec<Point>>, Error> {
        let MarkData::Block { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(geo
            .interiors()
            .iter()
            .map(|line| {
                line.0
                    .iter()
                    .map(|coord| Point {
                        x: coord.x,
                        y: coord.y,
                    })
                    .collect::<Vec<Point>>()
            })
            .collect::<Vec<Vec<Point>>>())
    }

    fn get_external(&self) -> Result<External, Error> {
        let MarkData::External(external) = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(External::from(external))
    }

    fn get_id(&self) -> MarkId {
        self.id
    }

    fn get_label(&self) -> Option<Arc<Label>> {
        let label = match &self.inner.read().data {
            MarkData::Block { label, .. } => label.clone(),
            MarkData::Label(label) => Some(label.clone()),
            MarkData::Line { label, .. } => label.clone(),
            MarkData::Point { label, .. } => label.clone(),
            _ => None,
        };

        label.map(|label| Arc::new(Label::from(label)))
    }

    fn get_line_geo(&self) -> Result<Vec<Point>, Error> {
        let MarkData::Line { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(geo
            .0
            .iter()
            .map(|coord| Point {
                x: coord.x,
                y: coord.y,
            })
            .collect::<Vec<Point>>())
    }

    fn get_point_geo(&self) -> Result<Point, Error> {
        let MarkData::Point { geo, .. } = &self.inner.read().data else {
            return Err(Error::UnmatchedMarkType);
        };

        Ok(Point::from(geo))
    }

    fn get_symbol_id(&self) -> Option<MarkId> {
        let mark = self.inner.read();
        let symbol_ref = match &mark.data {
            MarkData::Block { symbol, .. } => symbol,
            MarkData::Line { symbol, .. } => symbol,
            MarkData::Point { symbol, .. } => symbol,
            _ => &None,
        };

        symbol_ref.as_ref().map(|symbol_ref| symbol_ref.symbol)
    }

    fn get_symbol_set_id(&self) -> Option<String> {
        let mark = self.inner.read();
        let symbol_ref = match &mark.data {
            MarkData::Block { symbol, .. } => symbol,
            MarkData::Line { symbol, .. } => symbol,
            MarkData::Point { symbol, .. } => symbol,
            _ => &None,
        };

        symbol_ref
            .as_ref()
            .map(|symbol_ref| symbol_ref.symbol_set.to_string())
    }

    fn insert_block_interior(&self, index: u64, interior: Vec<Point>) -> Result<(), Error> {
        let MarkData::Block { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        let mut interiors = geo
            .interiors()
            .iter()
            .cloned()
            .collect::<Vec<primitives::Line>>();
        interiors.insert(
            index as usize,
            primitives::Line::from(
                interior
                    .into_iter()
                    .map(|point| (point.x, point.y))
                    .collect::<Vec<(f64, f64)>>(),
            ),
        );

        *geo = primitives::Polygon::new(geo.exterior().clone(), interiors);

        Ok(())
    }

    fn is_block(&self) -> bool {
        self.inner.read().is_block()
    }

    fn is_external(&self) -> bool {
        self.inner.read().is_external()
    }

    fn is_label(&self) -> bool {
        self.inner.read().is_label()
    }

    fn is_line(&self) -> bool {
        self.inner.read().is_line()
    }

    fn is_point(&self) -> bool {
        self.inner.read().is_point()
    }

    fn new_label(&self) {
        let new_label = Arc::new(RwLock::new(mark::Label::default()));

        match &mut self.inner.write().data {
            MarkData::Block { label, .. } => *label = Some(new_label),
            MarkData::Label(label) => *label = new_label,
            MarkData::Line { label, .. } => *label = Some(new_label),
            MarkData::Point { label, .. } => *label = Some(new_label),
            _ => {}
        }
    }

    fn remove_block_interior(&self, index: u64) -> Result<(), Error> {
        let MarkData::Block { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        let mut interiors = geo
            .interiors()
            .iter()
            .cloned()
            .collect::<Vec<primitives::Line>>();
        interiors.remove(index as usize);

        *geo = primitives::Polygon::new(geo.exterior().clone(), interiors);

        Ok(())
    }

    fn remove_label(&self) -> Result<(), Error> {
        match &mut self.inner.write().data {
            MarkData::Block { label, .. } => *label = None,
            MarkData::Label(_) => {
                return Err(Error::UnmatchedMarkType);
            }
            MarkData::Line { label, .. } => *label = None,
            MarkData::Point { label, .. } => *label = None,
            _ => {}
        }

        Ok(())
    }

    fn set_block_exterior(&self, exterior: Vec<Point>) -> Result<(), Error> {
        let MarkData::Block { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        geo.exterior_mut(|ext| {
            *ext = primitives::Line::from(
                exterior
                    .into_iter()
                    .map(|point| (point.x, point.y))
                    .collect::<Vec<(f64, f64)>>(),
            );
        });
        Ok(())
    }

    fn set_block_interior(&self, index: u64, interior: Vec<Point>) -> Result<(), Error> {
        let MarkData::Block { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        if index as usize >= geo.interiors().len() {
            return self.add_block_interior(interior);
        }

        geo.interiors_mut(|int| {
            int[index as usize] = primitives::Line::from(
                interior
                    .into_iter()
                    .map(|point| (point.x, point.y))
                    .collect::<Vec<(f64, f64)>>(),
            );
        });
        Ok(())
    }

    fn set_external(&self, external: External) -> Result<(), Error> {
        let MarkData::External(ext) = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        *ext = external.try_into()?;

        Ok(())
    }

    fn set_line_geo(&self, line: Vec<Point>) -> Result<(), Error> {
        let MarkData::Line { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        *geo = primitives::Line::from(
            line.into_iter()
                .map(|point| (point.x, point.y))
                .collect::<Vec<(f64, f64)>>(),
        );
        Ok(())
    }

    fn set_point_geo(&self, x: f64, y: f64) -> Result<(), Error> {
        let MarkData::Point { geo, .. } = &mut self.inner.write().data else {
            return Err(Error::UnmatchedMarkType);
        };

        *geo = primitives::Point::new(x, y);
        Ok(())
    }

    fn set_symbol_ref(&self, symbol_set_id: String, symbol_id: SymbolId) -> Result<(), Error> {
        if let MarkData::Label(_) = self.inner.read().data {
            return Err(Error::UnmatchedMarkType);
        }

        let Ok(symbol_set_id) = SymbolSetId::parse_str(&symbol_set_id) else {
            return Err(Error::InvalidUuid(symbol_set_id));
        };

        match &mut self.inner.write().data {
            MarkData::Block { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            MarkData::Line { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            MarkData::Point { symbol, .. } => {
                *symbol = Some(SymbolRef::new(symbol_set_id, symbol_id))
            }
            _ => unreachable!(),
        }
        Ok(())
    }
}

impl From<(MarkId, mark::Mark)> for Mark {
    fn from((id, value): (MarkId, mark::Mark)) -> Self {
        Mark::from((id, Arc::new(RwLock::new(value))))
    }
}

impl From<(MarkId, Arc<RwLock<mark::Mark>>)> for Mark {
    fn from((id, value): (MarkId, Arc<RwLock<mark::Mark>>)) -> Self {
        Mark { id, inner: value }
    }
}

#[uniffi::export]
fn clone_mark(id: MarkId, mark: &Mark) -> Mark {
    let mut mark = (*mark.inner.read()).clone();
    mark.id = id;

    Mark::from((id, mark))
}
