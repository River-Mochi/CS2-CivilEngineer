// <copyright file="RoadEngineerBindings.ts" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import { bindValue, useValue } from "cs2/api";
export const CHANNEL = "CivilEngineer";
// HC owns the world guide/arc palette. CEN owns measurement appearance.
export const angleArcR$ = bindValue<number>("HoverColors", "AngleArcR", 89 / 255);
export const angleArcG$ = bindValue<number>("HoverColors", "AngleArcG", 1);
export const angleArcB$ = bindValue<number>("HoverColors", "AngleArcB", 115 / 255);
export const roadAngleTooltipsHidden$ = bindValue<boolean>(CHANNEL, "RoadAngleTooltipsHidden", false);
export const roadMeasurementStyleActive$ = bindValue<boolean>(CHANNEL, "RoadMeasurementStyleActive", false);

export const launcherLocation$ = bindValue<number>(CHANNEL, "LauncherLocation", 1);
export const roadEngineerReady$ = bindValue<boolean>(CHANNEL, "RoadEngineerReady", false);

export const measurementSystem$ = bindValue<number>(CHANNEL, "MeasurementSystem", 0);

const gameUnitSettings$ = bindValue<{ unitSystem: number }>("options", "unitSettings", { unitSystem: 0 });
const gameUsCustomaryUnits = 1;

// The game's options binding exposes the numeric value; cs2/l10n does not export UnitSystem at runtime.
export const useGameImperialUnits = () => useValue(gameUnitSettings$)?.unitSystem === gameUsCustomaryUnits;
