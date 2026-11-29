// Copyright (C) 2026 River-Mochi.
// GPL-3.0-or-later with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION.
import { trigger } from "cs2/api";
import { ModRegistrar } from "cs2/modding";
import { CHANNEL } from "./panel/bindings/RoadEngineerBindings";
import { VanillaComponentResolver } from "./utils/vanilla/VanillaComponentResolver";
import { registerRoadMeasurementStyle } from "./entry/RoadMeasurementStyle";
import { RoadEngineerEntry } from "./roadEngineer/RoadEngineerPanel";
import "./roadEngineer/RoadMeasurementStyle.global.scss";

const register: ModRegistrar = registry => {
  const status = (text: string) => {
    // Diagnostics must never interrupt UI registration if C# bindings are not ready.
    try { trigger(CHANNEL, "ReportUIStatus", text); } catch { /* optional diagnostic */ }
  };
  try { VanillaComponentResolver.setRegistry(registry); status("resolver-ready"); }
  catch (error) { status("resolver-error: " + String(error)); }
  try { registerRoadMeasurementStyle(registry); status("registered:RoadMeasurementStyle"); }
  catch (error) { status("measurement-error: " + String(error)); }
  try { registry.append("Game", RoadEngineerEntry); status("registered:Game"); }
  catch (error) { status("game-error: " + String(error)); }
  try { registry.append("Editor", RoadEngineerEntry); status("registered:Editor"); }
  catch (error) { status("editor-error: " + String(error)); }
};
export default register;
