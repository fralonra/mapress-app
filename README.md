# Mapress

![License](https://img.shields.io/github/license/fralonra/mapress-app)
[![Discord](https://img.shields.io/discord/1579405840002187336?color=%237289DA&logo=discord&logoColor=%23FFFFFF)](https://discord.gg/YVthmfGYBz)
![Downloads](https://img.shields.io/github/downloads/fralonra/mapress-app/total)
![Latest version](https://img.shields.io/github/v/release/fralonra/mapress-app)

Mapress is a free and open-source 2D map editor designed for cartographers. With Mapress, you can create maps without needing GIS knowledge or external datasets.

Its main features include:

- Add points, lines, and blocks to represent geographic features.
- Add labels to your maps.
- Edit topographic data.
- Customize symbol sets and color palettes.
- Export maps as image files.

Mapress is actively developed, with more features planned for the future.

## Showcases

<table>
  <tr>
    <td><img src="https://raw.githubusercontent.com/fralonra/mapress-app/main/docs/examples/1.png" alt="preview"></td>
    <td><img src="https://raw.githubusercontent.com/fralonra/mapress-app/main/docs/examples/2.png" alt="preview"></td>
  </tr>
</table>

## Installation

Mapress is available for Linux, Windows, and macOS. Please visit the latest [release](https://github.com/fralonra/mapress-app/releases) page to download the appropriate package for your operating system.

## Handbook

New to Mapress? Check out the [Handbook of Mapress](https://www.patreon.com/mapress/posts/handbook-178724123) to learn about its basic concepts and features, and follow step-by-step tutorials to get started.

## Development

### Prerequisites

Make sure you have installed the following tools:

- [Rust](https://rust-lang.org/tools/install/)
- [.NET](https://dotnet.microsoft.com/en-us/download) >= 10.0
- [just](https://github.com/casey/just)
- [uniffi-bindgen-cs](https://github.com/casey/just)

For just and uniffi-bindgen-cs, you can install them by cargo:
```
cargo install just
cargo install uniffi-bindgen-cs --git https://github.com/NordSecurity/uniffi-bindgen-cs --tag v0.12.1+v0.32.2
```

### Build locally

Mapress consists of a Rust backend and a .NET frontend. Both need to be built separately.

First, clone the repository:
```
git clone https://github.com/fralonra/mapress-app.git
```

Next, build the backend using just:
```
cd backend && just
```

Finally, build the frontend:
```
cd src/Mapress && dotnet build
```

### Bug Reports

Found a bug? Please report it through the [issue](https://github.com/fralonra/mapress-app/issues/new/choose) tracker.

Mapress stores its log files in the `logs` directory under the application's installation directory. When reporting a bug, it's recommended to attach any relevant log files to help with troubleshooting.

## Sponsor

Mapress is free and open-source software. You can support its development by sponsoring the project on [Patreon](https://www.patreon.com/cw/mapress/).