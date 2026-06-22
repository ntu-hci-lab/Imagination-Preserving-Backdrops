# Asset and package notices

This repository contains the project scene, its directly required source assets, and the configuration needed to restore its Unity packages.

## Project assets

The project authors have confirmed that the following assets may be redistributed with this repository:

- Panorama and interface artwork under `Assets/360test/`, plus `Assets/地海巫師.jpg` and `Assets/圓形.png`.
- The GenSenRounded-R font source and generated TextMesh Pro font asset under `Assets/TextMesh Pro/Fonts/`.
- Scene materials, shaders, scripts, and Unity configuration included in this repository.

## Unity packages

Unity, URP, OpenXR, TextMesh Pro, and Meta XR SDK packages are not vendored in this repository. Their exact package references are recorded in `Packages/manifest.json` and `Packages/packages-lock.json`, and Unity Package Manager downloads them when the project is opened. Their respective upstream license terms continue to apply.
