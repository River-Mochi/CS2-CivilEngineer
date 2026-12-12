// <copyright file="index.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import { trigger, useValue } from "cs2/api";
import { Button, Tooltip } from "cs2/ui";
import { ModRegistrar } from "cs2/modding";
import { CHANNEL, launcherLocation$, roadEngineerReady$ } from "./panel/bindings/RoadEngineerBindings";
import protractorIcon from "../images/protractor.svg";
import launcherStyles from "./entry/ModIconButton.module.scss";
import { VanillaComponentResolver } from "./utils/vanilla/VanillaComponentResolver";
import { registerRoadMeasurementStyle } from "./entry/RoadMeasurementStyle";
import { ReplaceSpeedMarker, RoadEngineerEntry, RulerLabels } from "./roadEngineer/RoadEngineerPanel";
import "./roadEngineer/RoadMeasurementStyle.global.scss";

const Launcher = ({ location }: { location: number }) => {
  const ready = useValue(roadEngineerReady$);
  const selected = useValue(launcherLocation$);
  const corner = selected === 0 || selected === 2 ? selected : 1;
  if (!ready || (location !== 2 && location !== corner)) return null;
  return <div className={launcherStyles.anchor}>
    <Tooltip tooltip="Civil Engineer">
      <Button variant="floating" src={protractorIcon} onSelect={() => trigger(CHANNEL, "TogglePanel")} />
    </Tooltip>
  </div>;
};
const TopLeftLauncher = () => <Launcher location={0} />;
const TopRightLauncher = () => <Launcher location={1} />;
const UniversalLauncher = () => <Launcher location={2} />;
// Mount ruler readouts on both game and editor roots, independent of the draggable panel.
const CityRoadEngineerEntry = () => <>
    <RulerLabels />
    <RoadEngineerEntry cityPanel />
</>;

const EditorRoadEngineerEntry = () => <>
    <RulerLabels />
    <RoadEngineerEntry />
</>;

const register: ModRegistrar = registry => {
  const status = (text: string) => {
    // Diagnostics must never interrupt UI registration if C# bindings are not ready.
    try { trigger(CHANNEL, "ReportUIStatus", text); } catch { /* optional diagnostic */ }
  };
  try { VanillaComponentResolver.setRegistry(registry); status("resolver-ready"); }
  catch (error) { status("resolver-error: " + String(error)); }
  try { registerRoadMeasurementStyle(registry); status("registered:RoadMeasurementStyle"); }
  catch (error) { status("measurement-error: " + String(error)); }
  try { registry.append("Game", CityRoadEngineerEntry); status("registered:Game"); }
  catch (error) { status("game-error: " + String(error)); }
  try { registry.append("Game", ReplaceSpeedMarker); status("registered:ReplaceSpeedMarker"); }
  catch (error) { status("speed-marker-error: " + String(error)); }
  try { registry.append("Editor", EditorRoadEngineerEntry); status("registered:Editor"); }
  catch (error) { status("editor-error: " + String(error)); }
  try { registry.append("GameTopLeft", TopLeftLauncher); } catch (error) { status("GTL-error: " + String(error)); }
  try { registry.append("GameTopRight", TopRightLauncher); } catch (error) { status("GTR-error: " + String(error)); }
  try { registry.append("UniversalModMenu", UniversalLauncher); } catch (error) { status("UMM-error: " + String(error)); }
};
export default register;
