# Changelog for the HRA Organ Gallery

## Known issues
* Rendering issues cause lack of transparency between organs and tissue blocks 
* Jagged edges along text labels and background can occur

## v2.5.2 - 2026-12-03

### Added in v2.5.2

* Added updated tissue blocks in preparation of HRA v2.6

## v2.5.1 - 2026-12-01

### Added in v2.5.1

* Fixed a scaling issue in comparison scene

## v2.5 - 2026-10-08

### Added in v2.5

* Added ability to visualize mean gene expression across anatomical structures in selected organ
* Added organ explosion functionality
* Added initial anatomical structure labels
* Major code clean-up under the hood (using [Assembly Definition](https://docs.unity3d.com/6000.6/Documentation/Manual/cus-asmdef.html) files)

## v2.4 - 2026-06-10

### Added in v2.4

* Added four new organs from HRA v2.5
* Minor bug fixes and clean-up

## v2.3 - 2026-05-01

### Added in v2.3

* Added new scenes for Lee (CIFAR), glom (FTU), and multiscale comparison

## v2.2.1 - 2026-04-09

### Added in v2.2.1

* Updated Bader-Xing and Zhu scenes for recordings for paper
* Restored Small Organs scene
* Updated Small organs scene with transaprent material for tissue block in RUI in context component

## v2.2 - 2026-03-23

### Added in v2.2

* Updated test scene for HRApop in VR
* Fixed minor bug with color schemes in R03 test scene

## v2.1 - 2026-2-28

### Added in v2.1

* Added new scene with light sheet and confocal datasets from the large intestine (Alex Yu Hin Wong)
* Added test scene for pathology training in VR

## v2.0 - 2025-12-19

### Added in v2.0

* Added initial cell type populations for female heart (2D and 3D) on level 10<sup>-1</sup>
* Added elevator transition for 10<sup>-1</sup> level
* Added scene with Bader-Xing liver data on 10<sup>-4</sup> level

## v1.6 - 2025-12-10

### Added in v1.6

* Added new skyboxes with orders of magnitude on a logarithmic line
* Added 3D component for showing extraction sites inside relevant 3D reference organs in all applicable scenes
* Replaced grip button with trigger as binding for `select` action
* Added two new organs from HRA v2.4
* Added updated tissue blocks as of December 2025

## v1.5.2 - 2025-10-24

### Added in v1.5.2

* Added ability to show/hide tissue blocks 
* Updated tissue blocks in Whole Body level for October 2025 (1,746)
* Updated scale cube prefab (now with dark background in HRA Blue and white icons + font)
* Fixed minor bugs across elevator and Small Organ scenes

## v1.5.1 - 2025-10-21

### Added in v1.5.1

* Updated material and font color for scale icon cubes

## v1.5 - 2025-10-13

### Added in v1.5

* Added elevator transition scenes
* Added new scale cubes with icons
* Added updated Miao scene
* Added updated Bader scene
* Added Zandstra scene
* Added basic builds for Zhu and Wong scenes

## v1.4 - 2025-06-12

### Added in v1.4

* Fixed 17 minor and major bugs
* Re-ran pipeline to cache data from HRA API

## v1.3 - 2025-06-11

### Added in v1.3

* Added updated female skin model

## v1.2 - 2025-06-11

### Added in v1.2

* Lighting improvements in two scenes

## v1.1 - 2025-06-11

### Added in v1.1

* Added organs from HRA v2.3 (mouth, updated L/R palatine tonsils, skins for both sexes)
* Added CeCe and Squiggy from [https://cns-iu.github.io/hra-scrollytelling/](https://cns-iu.github.io/hra-scrollytelling/) to the 10<sup>-3</sup> level

## v1.0 - 2025-05-15

### Added in v1.0

* Refactored data fetching
* Major code cleaning effort

## v0.12.11 - 2025-05-05

### Added in v0.12.11

* Added new data from Gary Bader and team
* Refactored keyboard and elevator buttons

## 0.12.10 - 2025-04-24

### Added in 0.12.10

* Removed Easter surprise

## 0.12.9 - 2025-04-10

### Added in 0.12.9

* Added an Easter surprise

## 0.12.8 - 2025-03-29

### Added in 0.12.8

* Removed buggy outlines
* Remade elevator buttons

## 0.12.7 - 2025-03-04

### Added in 0.12.7

* Fixed bugs in Cell Groups level
* Added labels to skyboxes
* Adjusted material of speeder reader panel
* Updated speeder reader prefab

## 0.12.6 - 2025-03-03

### Added in 0.12.6

* New skyboxes in all levels

## 0.12.5 

### Added in 0.12.5

* Added new scenes to build (inaccessible for now)

## 0.12.4

### Added in 0.12.4

* Minor bug fixes

## 0.12.3

### Added in 0.12.3
 
** Minor graphical improvements

## 0.12.2 - 2025-01-10

### Added in 0.12.1

* Added new level with STORM microscopy data
* Added initial ability to disentangle tissue blocks
* Adjusted font size on keyboard
* Added lymph node level
* Renamed levels
* Added 3D Reference Objects from HRA v2.2
* Changed material on holo cube
* Other minor adjustments


## 0.12.1 - 2024-10-21

### Added in 0.12.1

* Changes to language in Large FTUs level
* Added language on store entry

## 0.12.0 - 2024-10-20

### Added in 0.12.0

* Added a new level: 10<sup>-3</sup>, labeled "Large FTUs," with a series of visualizations for senescence hallmarks on a Visium slide for a female donor with 4,992 spots and 8 hallmarks each
* Added 2D plots (scatter graphs) from a Jupyter Notebook as auxiliary visualizations
* Cleaned legend displays in all open levels
* Added XYZ gizmo using axes with same colors as [RUI](https://apps.humanatlas.io/rui/)
* Updated language in level 10<sup>-3</sup> based on input from data providers
* <b>Summary</b>:
On the surface, v0.12.0 brings a whole new level to the application, literally! The 10^-3 level introduces a 3D stepped relief map plus auxiliary 2D plots made with seaborn that show 4,992 spots with 8 senescence hallmarks for a 6.5mm x 6.5mm Visium slide in the male brain, courtesy of Hemali Phatnani’s lab. Additionally, we performed aesthetic clean-ups across all 3 open levels and added new scaling cubes as well as scaling gizmos to each scene to hammer home the increasingly important multiscale aspect of the HRA. Under the hood, we applied object-oriented programming principles to make future addition of levels and rooms within levels easier and more scalable. 

## 0.11.3 - 2024-10-10

### Added in 0.11.3

* Added a scale cube that resizes with the grab cylinder
* The scale bar over the user's left wrist now also rescales with the grab cylinder

## 0.11.2 - 2024-05-14

### Added in 0.11.2

* Adjusted elevator labels
* Adjusted sizing for endothelial cells
* Adjust colors for endothelial cells
* Changes to material on mammary glands

## 0.11.1 - 2024-05-09

### Added in 0.11.1

* Adjusted elevator labels
* Applied new color scheme to cells

## 0.11.0 - 2024-05-09

### Added in 0.11.0

* Added new scene for showing skin 3D data: 
  * Source: Human melanoma in-situ with 3D confocal imaging, doi: [10.1101/2023.11.10.566670](https://doi.org/10.1101/2023.11.10.566670), courtesy of: Clarence Yapp, Harvard Medical School
* Shown are ~11,000 cells of 13 cell types in 3D. They can be grabbed, moved, rotated, and scaled with dual hand input
* Added functionality to second elevator button to access scene
* Minor clean-ups in Main scene

## 0.10.0 - 2024-05-06

### Added in 0.10.0

* Added ray interactors instead of direct interactors for keyboard input and grab cylinder interactions
* Added code to ingest 3D cell positions; cell visualization planned for upcoming release

## 0.9.2 - 2024-03-04

### Added in 0.9.2

* Removed AS in brain that do not collide with any tissue blocks as of 3/4/24
* Reorganized sex, laterality, organ reset buttons on keyboard

## 0.9 - 2024-02-24

### Added in 0.9

* Adjusted entire setting, now plain white skybox with grid floor
* Removed low-res organs in the middle, left only skin
* Now showing and adding highlight to currently selected hi-res organ in the middle
* Prettified keyboard button highlight on hover
* Optimized FPS

## 0.8.6 - 2024-02-09

### Added in 0.8.6

* Changed keyboard label font to Metropolis
* Added new skybox from [https://polyhaven.com/a/autumn_field](https://polyhaven.com/a/autumn_field) or [https://polyhaven.com/a/qwantani_puresky](https://polyhaven.com/a/qwantani_puresky)
* Changed lighting across scene, moved floor up towards dome
* Implemented HRA Style Guide (colors, basic iconography)
* Added dynamic content to monitor (selected organ, number of tissue blocks, etc.)

## 0.8.5 - 2024-02-02

### Added in 0.8.5

* Fixed bugs with keyboard
* Changed grip color from yellow to blue

## 0.8.4 - 2024-01-15

### Added in 0.8.4

* Added a mode switch so between movement and tissue block explode
* This is to clearly separate user input schemes for the joy stick
* Fine-tuned grab scaling for organ cylinder

## 0.8.3 - 2024-01-14

### Added in 0.8.3

* Complete redesign of entire application
* Uses anatomical theater now
* Added keyboard to let user select organ
* Added continuous move with tunneling vignette for movement
* Added ability to move, rotate, scale selected organ

## 0.6.5 - 2023-07-07

### Added in 0.6.5

* Improved loading time on scene setup
* Removed minor bugs
* Cleaned code and improved documentation

## 0.6.4 - 2023-03-24

### Added in 0.6.4

* Improved user interface for cell type panel
* Removed annotations for VR controllers (will likely replace in a future version)

## 0.6.3 - 2023-03-21

### Added in 0.6.3

* Adjusted display of CTs per AS in selected tissue block
* Solved bug where multiple tissue blocks were highlighted when hovering over neighboring tissue blocks
* Added new splash screen

## 0.6.2 - 2023-03-17

### Added in 0.6.2

* Added code to get all cell types to be expected in selected tissue block (on click)
* cleaned code in Main scene

## 0.6.1 - 2023-03-04

### Added in 0.6.1

* Removed code at scene load that checks for cell type counts on GitHub (speeds up scene load significantly)
* Grouped dragon model in skin F left hand to Environment game object

## 0.6 - 2023-01-13

### Added in 0.6

* Complete redesign of stages (now all in one scene)
* App now pulls organs and tissue blocks dynamically from [CCF API](https://ccf-api.hubmapconsortium.org)
* Added basic extrusion system to lay out organs in 2D by body system and individually with input from controller
* Basic dev UI display showing number of tissue blocks, matching cell type counts founds on GitHub, and tissue blocks with such cell type counts

## 0.5 - 2022-01-05

### Added in 0.5

* Added new CCF reference organs from 12/2022 release
* Brought the female in Stage 1 closer to the user
* Added labels over each organ on Stage 2
* Made the required play area smaller so the user can reach the female in Stage 1 and the kidney box in Stage 3 more easily
* Add teleportation to Stages 1 and 3 

## 0.4.1 - 2021-12-29

### Added in 0.4.1

* Adjusted height of skin reference organ in Stage 1
* Made outline of anatomical structures thinner in Stage 2
* Added annotation that #cells in the entire organ is actually larger in Stage 3
* Replaced the music

## 0.4.0 - 2021-11-27

### Added in 0.4.0

* Added Stage 3 (cells) with CellxGene data for the male left kidney
* Refined Stage 1 with light effects
* Implemented basic SceneSelector via spheres
* Added annotations for all stages
* Added music (for testing purposes) 

## 0.3.5.1 - 2021-10-26

### Added in 0.3.5.1

* Replaced highlight marker with outline
* Implemented simple annotation for controller

## 0.3.5 - 2021-10-19

### Added in 0.3.5

* More organs added
* Fixed issue where organ explosion value was resized during user input even when not selected
* Added organ selector and highlighter
* Added teleportation platforms

## 0.3.4.1 - 2021-10-6

### Added in 0.3.4.1

* Initial commit to GitHub
* First build in alpha channel shared with other users via App Lab
* Individual organ view with heart and lung