use std::sync::Arc;

use mapress_core::{document, project, resource_manager, vector::mark::ExternalId};
use mapress_mpp::{MppPacker, read_from_file};
use parking_lot::RwLock;

use crate::{
    document::Document,
    errors::Error,
    external::{External, ExternalType},
    primitive::Point,
};

#[derive(uniffi::Object)]
pub struct Project {
    inner: Arc<RwLock<project::Project>>,
    pub resource: Arc<RwLock<resource_manager::ResourceManager>>,
}

#[uniffi::export]
impl Project {
    #[uniffi::constructor]
    fn new() -> Self {
        Project::from((
            project::Project::default(),
            resource_manager::ResourceManager::default(),
        ))
    }

    fn get_author(&self) -> Option<String> {
        self.inner.read().meta.author.clone()
    }

    fn get_document(&self, index: u64) -> Result<Document, Error> {
        let documents = &self.inner.read().documents;
        let limit = documents.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        documents
            .iter()
            .nth(index as usize)
            .map(|document| Document::from(document.clone()))
            .ok_or(Error::InvalidIndex(index, documents.len() as u64))
    }

    fn get_document_count(&self) -> u64 {
        self.inner.read().documents.len() as u64
    }

    fn get_documents(&self) -> Vec<Arc<Document>> {
        self.inner
            .read()
            .documents
            .iter()
            .map(|document| Arc::new(Document::from(document.clone())))
            .collect::<Vec<Arc<Document>>>()
    }

    fn get_name(&self) -> String {
        self.inner.read().meta.name.clone()
    }

    fn load_external_image(&self, path: String) -> Result<External, Error> {
        let img = image::open(path)?.to_rgba8();

        let width = img.width();
        let height = img.height();

        let id = ExternalId::new_v4();
        let image = resource_manager::ImageResource {
            width,
            height,
            buffer: Box::new(img.to_vec()),
        };
        self.resource.write().load_external_image(id, image);

        Ok(External {
            id: id.to_string(),
            ty: ExternalType::Image(Point { x: 0.0, y: 0.0 }),
        })
    }

    fn new_document(&self) -> Result<u64, Error> {
        let documents = &mut self.inner.write().documents;
        if documents.len() >= u64::MAX as usize {
            return Err(Error::DocumentLimitReached);
        }

        documents.push(Arc::new(RwLock::new(document::Document::default())));
        Ok((documents.len() - 1) as u64)
    }

    fn remove_document(&self, index: u64) -> Result<(), Error> {
        let limit = self.inner.read().documents.len() as u64;
        if index >= limit {
            return Err(Error::InvalidIndex(index, limit));
        }

        self.inner.write().documents.remove(index as usize);
        Ok(())
    }

    fn set_author(&self, author: Option<String>) {
        self.inner.write().meta.author = author;
    }

    fn set_name(&self, name: String) {
        self.inner.write().meta.name = name;
    }
}

impl From<(project::Project, resource_manager::ResourceManager)> for Project {
    fn from(value: (project::Project, resource_manager::ResourceManager)) -> Self {
        Project {
            inner: Arc::new(RwLock::new(value.0)),
            resource: Arc::new(RwLock::new(value.1)),
        }
    }
}

#[uniffi::export]
fn load_project(path: String) -> Result<Project, Error> {
    match read_from_file(&path) {
        Ok(project) => Ok(Project::from(project)),
        Err(err) => Err(Error::from(err)),
    }
}

#[uniffi::export]
fn save_project(project: &Project, path: String) -> Result<(), Error> {
    MppPacker::from_project(&project.inner.read())
        .with_resource(&project.resource.read())
        .write_to_file(&path)
        .map_err(|err| Error::from(err))
}
