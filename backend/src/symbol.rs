use crate::{CoreSymbol, Symbol};

#[uniffi::export]
impl Symbol {
    fn get_id(&self) -> String {
        self.inner.read().id.to_string()
    }

    fn is_block(&self) -> bool {
        self.inner.read().is_block()
    }

    fn is_line(&self) -> bool {
        self.inner.read().is_line()
    }

    fn is_point(&self) -> bool {
        self.inner.read().is_point()
    }
}
