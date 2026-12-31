# Changelog

All notable changes to the `G4.Api` package are listed here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Each version heading matches a GitHub release tag without
its `v` prefix and the NuGet package version.

## 2026.12.31.85

### Changed

- `G4.Api` uses the engine packages `2026.12.31.4` and the G4 plugins packages `2026.12.31.190`.

### Fixed

- `SendUser32Keys` and `SendUser32KeyboardKey` send long input with short pauses in parts. Such input used to run into the
  command timeout.
- `SendUser32Keys` and `SendUser32KeyboardKey` name the element that they did not find. They used to report only that the
  time ran out.

## 2026.12.30.84

### Added

- Flows can automate Java Swing applications with the `SwingDriver` and the Swing actions of the G4 plugins.

### Changed

- `G4.Api` uses the engine packages `2026.12.30.3` and the G4 plugins packages `2026.12.30.189`. The User32 keyboard
  actions need the UIA driver server `2026.12.30.52` or later.
- Every User32 action fails with a clear error when the session has no UIA driver. Before, only
  `InvokeUser32DragAndDrop` failed; the others did nothing and the rule passed.
- `SendUser32Keys` and `SendUser32KeyboardKey` fail when a key, a keyboard layout or a delay is not valid.
  `SendUser32Keys` also rejects text with a line break; send `Enter` with `SendUser32KeyboardKey`. Input whose pauses
  take more than 20 seconds is sent in parts, so the parts before a wrong character are already typed.
- A User32 delay of `0` means no pause. Without a delay, the pause stays 100 ms.

## 2026.12.14.83

### Fixed

- `IAutomationClient.StopAutomation` and `IFlowsClient.StopAutomation` stop the whole automation. Before, a Stop
  request closed only the driver of the automation: a job or a stage with its own driver kept running, the data rows
  that waited for their turn still started, and the call returned while the run went on. Now the engine stops every
  run of the automation id, with all its data rows, stages, jobs and Parallel lanes, and the call returns when the
  runs have ended. It returns 1 when they are still ending after 60 seconds.

### Changed

- A Stop request closes only the drivers the stopped runs opened themselves. A driver a run reached with `Id(...)`
  stays open.
- `G4.Api` uses the engine packages 2026.12.14.115 and the G4 plugins packages 2026.12.14.186, which add the
  `StopAutomation` action.

### Removed

- The cancellation sources the clients kept per automation id. Nothing in a run read them.

## 2026.12.03.82

### Changed

- `G4.Api` uses the engine packages 2026.12.3.114 and the G4 plugins packages 2026.12.3.185.

## 2026.12.02.81

### Added

- The `G4.Plugins.*` packages 2026.12.2.184 add the SAP replay plugins `SendSapVirtualKey`, `InvokeSapMethod` and
  `SetSapProperty`, which run on the SAP driver, and give every workflow manifest an MCP tool title.

### Changed

- `G4.Api` uses the `G4.Plugins.*` packages 2026.12.2.184. The engine packages stay at 2026.11.25.113 and the
  `G4.WebDriver*` packages at 2026.11.25.21.

## 2026.11.25.80

### Added

- The `G4.Plugins.*` packages 2026.11.25.178 add the Android replay plugins `InvokeLongClick` and `SwitchActivity`.

### Changed

- `G4.Api` uses the engine packages 2026.11.25.113, which now include `G4.Abstraction.WebDriver`, and the
  `G4.Plugins.*` packages 2026.11.25.178. It resolves one version of every lower package: `G4.WebDriver*`
  2026.11.25.21 and `G4.Abstraction.Cli` and `G4.Abstraction.Logging` 2026.11.25.27.
- The release pipeline runs the unit tests again, on Windows, without the `LocalOnly` category. A failed test fails
  the job, and the package and the GitHub release are published only after the tests pass.

### Fixed

- The integration tests are discovered again. `MultiPhaseDriverTests` declared a second `[AssemblyInitialize]`
  method, which MSTest rejects for the whole assembly, so no integration test ran. The method set an unused
  `TestRunId` property and is removed.

## 2026.11.25.78

### Added

- The `G4.Plugins.*` packages 2026.11.25.177 add the `InvokeMiddleClick` and `InvokeUser32MiddleClick` plugins and
  the `Relative` switch of `InvokeScroll`.

### Changed

- `G4.Api` uses the engine packages 2026.11.25.111 and the `G4.Plugins.*` packages 2026.11.25.177, so it resolves
  the same `G4.WebDriver` 2026.11.25.20 and `G4.Abstraction.*` 2026.11.25.26 as the engine.
- The README describes the build instead of linking to a guide outside the repository.

## 2026.11.25.77

### Changed

- Updated the `G4.Plugins.*` packages to 2026.11.25.175, which move `InvokeInputActions` to the Containers toolbox
  group and give the input actions their own Input Actions group.

## 2026.11.24.76

### Changed

- Updated the `G4.Plugins.*` packages to 2026.11.24.174, which add `InvokeDragAndDrop` and
  `InvokeUser32DragAndDrop` and mark the input actions as web only.

## 2026.11.24.75

### Changed

- Updated the engine packages to 2026.11.24.109 and the `G4.Plugins.*` packages to 2026.11.24.173, which add the
  `InvokeInputActions` container and the input action plugins.

## 2026.11.23.74

### Added

- The automation and flow clients raise the `ParallelInvoking` and `ParallelInvoked` events for Parallel containers
  in jobs and stages.

### Changed

- `G4.Api` references the released engine packages 2026.11.23.105 and `G4.Plugins.*` packages 2026.11.23.171.
- The automation and flow clients rethrow a `G4SessionNotCreatedException` to the caller instead of returning an
  empty response.
