use mapress_core::project::Project;
use mapress_mpp::read_from_file;

fn main() {
    let project: Project = read_from_file("a.mpp".to_owned()).unwrap();
}
