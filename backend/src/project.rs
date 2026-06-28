use std::sync::Arc;

use mapress_core::{document, project};
use mapress_mpp::{read_from_file, write_to_file};
use parking_lot::RwLock;

use crate::{document::Document, errors::Error};

#[derive(uniffi::Object)]
struct Project {
    inner: Arc<RwLock<project::Project>>,
}

#[uniffi::export]
impl Project {
    #[uniffi::constructor]
    fn new() -> Self {
        Project::from(project::Project::default())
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

    fn save(&self, path: String) -> Result<(), Error> {
        write_to_file(&*self.inner.read(), &path).map_err(|err| Error::from(err))
    }

    fn set_author(&self, author: Option<String>) {
        self.inner.write().meta.author = author;
    }

    fn set_name(&self, name: String) {
        self.inner.write().meta.name = name;
    }
}

impl From<project::Project> for Project {
    fn from(value: project::Project) -> Self {
        Project {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}

#[uniffi::export]
fn load_project(path: String) -> Result<Project, Error> {
    match read_from_file::<_, project::Project>(&path) {
        Ok(data) => Ok(Project::from(data)),
        Err(err) => Err(Error::from(err)),
    }
}
