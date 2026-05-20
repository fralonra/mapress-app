use std::sync::Arc;

use parking_lot::RwLock;

use crate::{CoreDocument, CoreProject, Document, Project};

#[uniffi::export]
impl Project {
    fn get_author(&self) -> Option<String> {
        self.inner.read().meta.author.clone()
    }

    fn get_document(&self, index: u32) -> Option<Arc<Document>> {
        self.inner
            .read()
            .documents
            .iter()
            .nth(index as usize)
            .map(|document| Arc::new(Document::from(document.clone())))
    }

    fn get_document_count(&self) -> u32 {
        self.inner.read().documents.len() as u32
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

    fn new_document(&self) -> Option<u32> {
        let documents = &mut self.inner.write().documents;
        if documents.len() >= u32::MAX as usize {
            return None;
        }
        documents.push(CoreDocument::default());
        Some((documents.len() - 1) as u32)
    }

    fn remove_document(&self, index: u32) -> bool {
        let index = index as usize;
        let documents = &mut self.inner.write().documents;
        if index >= documents.len() {
            return false;
        }
        documents.remove(index);
        true
    }

    fn set_author(&self, author: Option<String>) {
        self.inner.write().meta.author = author;
    }

    fn set_name(&self, name: String) {
        self.inner.write().meta.name = name;
    }
}

impl From<CoreProject> for Project {
    fn from(value: CoreProject) -> Self {
        Project {
            inner: Arc::new(RwLock::new(value)),
        }
    }
}
