# CLAUDE.md

Working notes for Claude Code on the HRA Organ Gallery (VR app for the Human Reference Atlas). Keep this file current: add new insights as they are discovered.

## Project

- Unity project lives in `hra-organ-gallery/` (Unity **2022.3.62f3**, URP 14, XR Interaction Toolkit 2.6.4, OpenXR/Oculus, XR Hands).
- Repo root holds docs only (README, CHANGELOG, user-manual, dataset notes).
- Scenes: `hra-organ-gallery/Assets/Scenes/` (Whole Body, Small Organ, Large FTUs, Cell Groups (…), HRApopVisualizer, Pathology, LoadingScreen-*, …).
- Third-party deps: UPM (`Packages/manifest.json`, incl. R3 via git, SpaceNavigator), NuGetForUnity DLLs in `Assets/Packages` (CsvHelper, R3, YamlDotNet; all auto-referenced), GLTFUtility vendored in `Assets/GLTFUtility-master`.

## Assembly definitions

One asmdef per folder, named `HRAOrganGallery.<Folder>` (asmdef file lives in that folder). Layers, bottom to top; an assembly may only reference assemblies in lower layers:

| Layer | Assembly (folder) | Project references |
|---|---|---|
| 0 | `QuickOutline` (`Assets/Resources/QuickOutline/Scripts`), `.Interfaces`, `.Utils`, `.Test` | none |
| 1 | `.Data`, `.Services` | Data: Interfaces, Utils, QuickOutline · Services: Utils |
| 2 | `.ScriptableObjects` (`Assets/ScriptableObjects`) | Data |
| 3 | `.Scene` | Data, ScriptableObjects, Utils (+ GLTFUtility) |
| 4 | `.ScaleBars`, `.Interaction` | ScaleBars: Scene, SO · Interaction: Interfaces, Data, QuickOutline, SO, Utils, Scene |
| 5 | `.UI` | Data, SO, Scene, Interaction |
| 6 | `.Visualization` | Interfaces, Utils, Data, SO, Interaction, UI |
| 7 | `.Wong` (UI), `.Old` (Utils, Data, SO, Interaction, Visualization) | |
| editor | `.Editor` (`Assets/Editor`, Editor-only) | all runtime assemblies |
| implicit | `Assembly-CSharp`: loose `.cs` in `Assets/` root, `SlimUI/`, `TutorialInfo/` | auto-references everything above |

What lives where (decided during the split, 2026-09-24):
- **Interfaces**: interfaces plus shared enums (`Sex`, `Laterality` in `IKeyboardButton.cs`, `UserInputState`).
- **Utils**: dependency-free helpers only (`Utils`, string/float extension methods, `MatrixExtensions`, `MaterialExtensions`, `LeavesFinder`). Helpers that need Data/SO types live elsewhere: `SceneUtils` (Scene: `PlaceOrgan`, `CreateTissueBlocks`), `CellTypeFrequencyUtils` (ScriptableObjects: `GetCellTypeFrequency`).
- **Data**: plain data types and API loaders (`Node`/`NodeArray` in `SceneLoader.cs`, `OrganData`, `TissueBlockData`, `CellSummaryDTO`, `CellTypeToColorMapping`/`CellTypeColorPair`, `CellTypeAnnotationTool`, `IApiResponseHandler`, `SceneConfiguration`).
- **Visualization** also holds the cell-layer probe feature (`CellLayerInteractable`, `LayerProbe*`) and HRApop loaders (`HRApop*`), because they depend on visualizers.

Rules when adding code:
- Put a script in the lowest layer whose dependencies it satisfies; never add a reference that points upward (Unity rejects cycles). If a low-level file needs a high-level type, move the file up or extract the shared type down.
- Code in any asmdef **cannot** reference loose scripts in `Assets/` root, `SlimUI/`, or `TutorialInfo/` (Assembly-CSharp).
- Extension methods (`.Color()`, `.Remap()`, …) are in `Assets.Scripts.Shared` in `.Utils`; a consumer needs both the `using` and the Utils reference.
- New package dependencies go into the `references` of the relevant `.asmdef`. Imported package samples have their own asmdefs, e.g. the XRI Spatial Keyboard (`Assets/Samples/XR Interaction Toolkit/2.6.4/Spatial Keyboard`, namespace `UnityEngine.XR.Interaction.Toolkit.Samples.SpatialKeyboard`) needs the reference `Unity.XR.Interaction.Toolkit.Samples.SpatialKeyboard` (already in `.Visualization`). Using TextMeshPro also requires `UnityEngine.UI`; XRI usually also requires `Unity.XR.CoreUtils`.
- Any `UnityEditor` usage in runtime code must be wrapped in `#if UNITY_EDITOR` (including the `using`).
- Move scripts together with their `.meta` (`git mv` both) to keep GUIDs and scene references.

## Data ingestion (Editor windows → ScriptableObjects)

External data (CSV files, HRA API responses) is turned into ScriptableObject assets by `EditorWindow`s in `Assets/Editor` (menu `Tools/…`), so runtime code reads assets instead of parsing or calling APIs. Template to copy: endpoint/path field + "Save to" + file name + button → `CreateInstance<SO…>()` → `AssetDatabase.CreateAsset`. Put the SO class in `Assets/ScriptableObjects` (asmdef `.ScriptableObjects`) and keep it free of Newtonsoft/CsvHelper types; parsing happens only in the Editor window.
- Existing windows: `IngestScene` (HRA API `/scene`, `/reference-organ-scene` → `SONodeArrayFromAPI`), `IngestAsBExpressions` (`Resources/as_b_mean.csv` → `SOAsBMeanExpressions`, typed rows `as_id, as_label, gene_id, gene_label, ensembl_id, mean_expr`), `IngestRuiReferenceData` (HRA API `/v1/rui-reference-data` → `SORuiReferenceData`), `IngestHeatmapCSV`, `TransformCsv`, and others.
- Downloads: `WebLoader.Get(url)` (`Scripts/Data/WebLoader.cs`, namespace `Assets.Scripts.Data`) works from editor code with `async void` button handlers. It logs errors and may return empty/error text, so check the result.
- CSV: use CsvHelper (`CsvReader` + `CultureInfo.InvariantCulture`, read fields by header name). HRA labels can contain quoted commas, so don't use `Split(',')` for new code.
- JSON: `JsonUtility` can't read dictionaries or `@id`/`@type` keys. `SceneLoader.Deserialize` works around the keys with string replaces (`@id`→`jsonLdId`, `@type`→`jsonLdType`, `"object":`→`"glbObject":`). For IRI-keyed objects, parse with Newtonsoft (`com.unity.nuget.newtonsoft-json`, usable in `.Editor`) via `JObject` and map fields by hand into `[Serializable]` classes. Unity can't serialize `Dictionary`, so store `List`s and rebuild a `[NonSerialized]` lookup lazily in the SO.
- `/v1/rui-reference-data` (~6 MB) has `organIRILookup` (keys `"organ|Sex|Side"`, side `Left`/`Right` or empty), `organSpatialEntities`, `anatomicalStructures`, `extractionSets`, `sceneNodeLookup`, `simpleSceneNodeLookup`, and `placementPatches`. Only `organIRILookup` and `simpleSceneNodeLookup` are ingested. Its scene nodes don't fit `Node`: `_lighting` is a string (`"pbr"`) and there is a `geometry` field, hence `RuiSceneNode`.
- Large assets: the project serializes assets as text (`m_SerializationMode: 2`). An SO with ~150k rows (`AsBMeanExpressions.asset`, 24 MB) freezes the default Inspector, so it has a custom read-only, paged inspector (`Editor/SOAsBMeanExpressionsEditor.cs`). Add one for any SO with a list over a few thousand entries.
- Everything under a `Resources/` folder ships in the player build. Keep source CSVs out of `Resources/` once they've been ingested, or they ship alongside the generated asset.

## Conventions and gotchas

- Namespaces are inconsistent: `HRAOrganGallery`, `HRAOrganGallery.Assets.Scripts.*`, `Assets.Scripts.*`, and some global. Do not mass-rename (UnityEvent bindings store type names).
- Duplicate type names exist in different scopes: `Cell` (`SOCellPositionList.cs` vs. nested in `CCFAPISPARQLQuery`), `Row` (`CellCount.cs`, `HeatmapData.cs`), `Node` (`SceneLoader.cs` vs. private in `Editor/SwcToLineMeshGenerator.cs`).
- Scenes/prefabs store `m_TargetAssemblyTypeName: …, Assembly-CSharp` for UnityEvents. Unity resolves these at runtime from the target object, so moving types between assemblies is safe; the strings update on the next save.
- Unity is usually open on this project (`Temp/UnityLockfile`), so batch-mode compiles are not possible. Check compile results in `Editor.log` (Windows: `%LOCALAPPDATA%\Unity\Editor\Editor.log`; macOS: `~/Library/Logs/Unity/Editor.log`; grep `error CS`) and the timestamps of `hra-organ-gallery/Library/ScriptAssemblies/*.dll`. Unity only recompiles when its window regains focus, so ask the user to switch to it. New scripts may also need a manual refresh (Assets → Refresh) before Unity generates their `.meta`.
- Offline compile check without Unity: run Unity's Roslyn (`<Unity>/Editor/Data/NetCoreRuntime/dotnet.exe <Unity>/Editor/Data/DotNetSdkRoslyn/csc.dll @file.rsp`). Use the `<HintPath>` references and `DefineConstants` from the Unity-generated `hra-organ-gallery/*.csproj`, and pass each assembly only its declared references. Drop `UNITY_EDITOR*` defines and UnityEditor DLLs to simulate a player build.
- Enter Play Mode Options: **Reload Domain off, Reload Scene on** (`EditorSettings.asset`: `m_EnterPlayModeOptions: 1`). Statics survive between play sessions, so every class with mutable static state (`Instance`, `static event`s, static `Action` fields, static caches such as `Outline.registeredMeshes`) has a `private static void ResetStaticState()` marked `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` that clears it. **Any new static field or event must be added to that class's `ResetStaticState()`** (create one if missing; it doesn't work in generic classes). To re-check, list `static` fields/events/properties in `Scripts/`, `ScriptableObjects/`, `Resources/QuickOutline/` and the loose `Assets/*.cs`, and compare against the reset methods.
- Many components subscribe to static events with lambdas and never unsubscribe (e.g. `UserInputStateManager.OnStateChanged += (s) => …` in `AdjustSphereSize`). The reset handles leaks across play sessions, but within one session, handlers of objects destroyed by a scene change still fire. Prefer named handlers with `+=` in `OnEnable` and `-=` in `OnDisable`.
- XR in the editor: the Standalone (Windows) XR loader is **Oculus only** (`Assets/XR/XRGeneralSettings.asset`). It works only when Meta Quest Link is the active OpenXR runtime (`HKLM\SOFTWARE\Khronos\OpenXR\1\ActiveRuntime`). If SteamVR is active, the log shows `Non-Oculus OpenXR runtime is not supported` and the headset/controllers don't track in Play mode.
- XR Device Simulator + disabled domain reload: XRI's `XRDeviceSimulatorLoader` instantiates the prefab from a static constructor (runs once per domain), so the simulator is missing from the second play session on. `Scripts/Scene/XRDeviceSimulatorPlayModeLoader.cs` (editor-only) re-instantiates it at `AfterSceneLoad` using the same XRI settings asset (`Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset`). The same "static constructor does the work" pattern in other packages breaks the same way.
- "Registering subsystem descriptor with duplicate ID 'OpenXR Hands'" warnings on entering Play mode are expected with domain reload disabled and harmless.
- Line endings are mixed (some files are committed as CRLF, most as LF; `core.autocrlf=true`). Some tools here (e.g., Git Bash `sed -i`) rewrite CRLF files as LF, producing whole-file diffs. Check `git ls-files --eol` and restore CRLF where the index has `i/crlf`.
