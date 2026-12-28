// <copyright file="RoadEngineerPanel.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import React, { useCallback, useEffect, useLayoutEffect, useRef, useState } from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { Button, Dropdown, DropdownToggle, DropdownItem, Scrollable } from "cs2/ui";
import { LocalizedNumber, Unit, useLocalization } from "cs2/l10n";
import type { LocElementType } from "cs2/l10n";
import { Color } from "cs2/bindings";
import { usePanelDrag } from "../panel/hooks/usePanelDrag";
import { useRepeatStep } from "../panel/hooks/useRepeatStep";
import { SideTooltip, SideTooltipProvider } from "../panel/tooltip/SideTooltip";
import { compactSwatchStyle, normalizeColorFieldValue } from "../panel/helpers/MochiPanelColorUtils";
import { VanillaComponentResolver } from "../utils/vanilla/VanillaComponentResolver";
import { CHANNEL, angleArcR$, angleArcG$, angleArcB$, roadAngleTooltipsHidden$, measurementSystem$, useGameImperialUnits } from "../panel/bindings/RoadEngineerBindings";
import rulerIcon from "../../images/measure-ruler.svg";
import chevronDownIcon from "../../images/chevron-down.svg";
import flagUS from "../../images/flag-us.svg";
import flagDE from "../../images/flag-de.svg";
import flagCN from "../../images/flag-cn.svg";
import flagJP from "../../images/flag-jp.svg";
import flagIN from "../../images/flag-in.svg";
import arcAngleIcon from "../../images/arc-angle.svg";
import statsIcon from "../../images/stats-curve-radius.svg";
import gearIconSrc from "../../images/GearLargeHole.svg";
import closeIconSrc from "../../images/Close.svg";
import dragGripIcon from "../../images/mochi-drag-grip.svg";
import dragGripHoverIcon from "../../images/mochi-drag-grip-hover.svg";
import fullViewIcon from "../../images/settings-full-view.svg";
import compactViewIcon from "../../images/settings-compact-view.svg";
import swatchStyles from "./RoadSwatches.module.scss";
import styles from "./RoadEngineerPanel.module.scss";
import { LocaleKey, usePanelLocalization } from "../localization";
import { engineeringStatus, formatMinimumRadius, quadrantBearing, slopeStatus } from "./RoadEngineerFormat";
import eyeOn from "../../images/EyeOnTransparent.svg";
import eyeOff from "../../images/EyeOffRedSlash.svg";
import compassIcon from "../../images/compass-svgrepo-com.svg";
import invisibleIcon from "../../images/invisible-network.svg";
import invisibleBrightIcon from "../../images/invisible-network-bright.svg";
import rulerActionGlow from "../../images/ruler-action-glow.svg";


const smoothRecovery$ = bindValue<boolean>(CHANNEL, "RoadSmoothRecovery", true);
const bold$ = bindValue<boolean>(CHANNEL, "RoadLabelBold", false);
const quadrant$ = bindValue<boolean>(CHANNEL, "RoadQuadrantBearing", false);
const hidden$ = bindValue<boolean>(CHANNEL, "RoadLabelsHidden", false);
const customPreset$ = bindValue<boolean>(CHANNEL, "RoadCustomPresetAvailable", false);
const automaticBackup$ = bindValue<boolean>(CHANNEL, "RoadAutomaticPresetBackupAvailable", false);
const presetFeedback$ = bindValue<number>(CHANNEL, "RoadPresetFeedback", 0);
const selectedSlopeLimit$ = bindValue<number>(CHANNEL, "RoadSelectedSlopeLimit", -1);
const showRoadSpeed$ = bindValue<boolean>(CHANNEL, "ShowRoadSpeed", true);
const showRoadDirection$ = bindValue<boolean>(CHANNEL, "ShowRoadDirection", true);
const showReplaceSpeed$ = bindValue<boolean>(CHANNEL, "ShowReplaceSpeed", true);
const replaceSpeedMarker$ = bindValue<string>(CHANNEL, "ReplaceSpeedMarker", "");
const roadSpeed$ = bindValue<string>(CHANNEL, "RoadSpeed", "");
const speedDisplayUnits$ = bindValue<number>(CHANNEL, "SpeedDisplayUnits", 0);
const showNetworkCost$ = bindValue<boolean>(CHANNEL, "ShowNetworkCost", false);
const invisibleNetworks$ = bindValue<boolean>(CHANNEL, "InvisibleNetworksVisible", false);
const constructionCost$ = bindValue<number>(CHANNEL, "NetworkConstructionCost", -1);
const constructionCostUnaffordable$ = bindValue<boolean>(CHANNEL, "NetworkCostUnaffordable", false);
const active$ = bindValue<boolean>(CHANNEL, "RoadEngineerActive", false);
const course$ = bindValue<string>(CHANNEL, "RoadEngineerCourse", "");
const engineeringAdvice$ = bindValue<string>(CHANNEL, "RoadEngineeringAdvice", "");
const engineeringProfile$ = bindValue<number>(CHANNEL, "EngineeringProfile", 0);
const badgeR$ = bindValue<number>(CHANNEL, "RoadBadgeR", 8 / 255);
const badgeG$ = bindValue<number>(CHANNEL, "RoadBadgeG", 41 / 255);
const badgeB$ = bindValue<number>(CHANNEL, "RoadBadgeB", 2 / 255);
const badgeA$ = bindValue<number>(CHANNEL, "RoadBadgeA", 1);
const customText$ = bindValue<boolean>(CHANNEL, "RoadBadgeCustomText", true);
const textR$ = bindValue<number>(CHANNEL, "RoadBadgeTextR", 1);
const textG$ = bindValue<number>(CHANNEL, "RoadBadgeTextG", 235 / 255);
const textB$ = bindValue<number>(CHANNEL, "RoadBadgeTextB", 128 / 255);
const enabled$ = bindValue<boolean>(CHANNEL, "RoadEngineerEnabled", true);
const matchHC$ = bindValue<boolean>(CHANNEL, "RoadEngineerMatchHC", false);
const panelOpacity$ = bindValue<number>(CHANNEL, "RoadEngineerPanelOpacity", 80);
const fullView$ = bindValue<boolean>(CHANNEL, "RoadEngineerFullView", true);
const settingsOpen$ = bindValue<boolean>(CHANNEL, "RoadEngineerSettingsOpen", false);
const settingsPinned$ = bindValue<boolean>(CHANNEL, "RoadEngineerSettingsPinned", false);
const measureActive$ = bindValue<boolean>(CHANNEL, "MeasureActive", false);
const rulerPanelOpen$ = bindValue<boolean>(CHANNEL, "RulerPanelOpen", false);
const measureState$ = bindValue<number>(CHANNEL, "MeasureState", 0);
const activeAreaKind$ = bindValue<number>(CHANNEL, "ActiveAreaKind", 0);
const rulerSettingsOpen$ = bindValue<boolean>(CHANNEL, "RulerSettingsOpen", true);
const surfaceBrushActive$ = bindValue<boolean>(CHANNEL, "SurfaceBrushActive", false);
const surfaceBrushStatus$ = bindValue<string>(CHANNEL, "SurfaceBrushStatus", "");
const canFillSurface$ = bindValue<boolean>(CHANNEL, "CanFillSurface", false);
const surfaceFillFeedback$ = bindValue<string>(CHANNEL, "SurfaceFillFeedback", "");
const areaSummary$ = bindValue<string>(CHANNEL, "AreaSummary", "");
const areaTotals$ = bindValue<boolean>(CHANNEL, "AreaTotals", true);
const areaContextKeys: LocaleKey[] = [
    "CivilEngineer.UI.Measure.AreaUnsupported",
    "CivilEngineer.UI.Measure.AreaSurface",
    "CivilEngineer.UI.Measure.AreaExtractor",
    "CivilEngineer.UI.Measure.AreaDistrict",
    "CivilEngineer.UI.Measure.AreaParkDistrict",
    "CivilEngineer.UI.Measure.AreaUnsupported",
];
const measurePointCount$ = bindValue<number>(CHANNEL, "MeasurePointCount", 0);
const measureMaxPoints$ = bindValue<number>(CHANNEL, "MeasureMaxPoints", 64);
const measureClosed$ = bindValue<boolean>(CHANNEL, "MeasureClosed", false);
const measureArea$ = bindValue<string>(CHANNEL, "MeasureArea", "");
const measureSurface$ = bindValue<boolean>(CHANNEL, "MeasureSurface", true);
const measureSnapNodes$ = bindValue<boolean>(CHANNEL, "MeasureSnapNodes", true);
const measureSegmentSlopes$ = bindValue<boolean>(CHANNEL, "MeasureSegmentSlopes", false);
const measureExtraHints$ = bindValue<boolean>(CHANNEL, "MeasureExtraHints", true);
const hideAreaMouseHints$ = bindValue<boolean>(CHANNEL, "HideAreaMouseHints", false);
const measureLiveAngle$ = bindValue<boolean>(CHANNEL, "MeasureLiveAngle", false);
const measureFollowNetwork$ = bindValue<boolean>(CHANNEL, "MeasureFollowNetwork", true);
const measureCurvedBoundary$ = bindValue<boolean>(CHANNEL, "MeasureCurvedBoundary", false);
const measureLineR$ = bindValue<number>(CHANNEL, "MeasureLineR", 0.18);
const measureLineG$ = bindValue<number>(CHANNEL, "MeasureLineG", 0.88);
const measureLineB$ = bindValue<number>(CHANNEL, "MeasureLineB", 1);
const measureLineWidth$ = bindValue<number>(CHANNEL, "MeasureLineWidth", 0.22);
const measurePointPercent$ = bindValue<number>(CHANNEL, "MeasurePointPercent", 100);
const measureGeometryScaleWithZoom$ = bindValue<boolean>(CHANNEL, "MeasureGeometryScaleWithZoom", true);
const measureTextR$ = bindValue<number>(CHANNEL, "MeasureTextR", 1);
const measureTextG$ = bindValue<number>(CHANNEL, "MeasureTextG", 0.8901960784313725);
const measureTextB$ = bindValue<number>(CHANNEL, "MeasureTextB", 0.2901960784313726);
const measureTextPercent$ = bindValue<number>(CHANNEL, "MeasureTextPercent", 120);
const measureBackgroundR$ = bindValue<number>(CHANNEL, "MeasureBackgroundR", 0.06);
const measureBackgroundG$ = bindValue<number>(CHANNEL, "MeasureBackgroundG", 0.08);
const measureBackgroundB$ = bindValue<number>(CHANNEL, "MeasureBackgroundB", 0.1);
const measureBackgroundA$ = bindValue<number>(CHANNEL, "MeasureBackgroundA", 0);
const measureZoomScale$ = bindValue<number>(CHANNEL, "MeasureZoomScale", 1);
const measureLabels$ = bindValue<string>(CHANNEL, "MeasureLabels", "");
const areaEdgeLabel$ = bindValue<string>(CHANNEL, "AreaEdgeLabel", "");
const areaEdgeLengths$ = bindValue<boolean>(CHANNEL, "AreaEdgeLengths", false);
const clearance$ = bindValue<string>(CHANNEL, "RoadClearance", "");
const measureDistance$ = bindValue<string>(CHANNEL, "MeasureDistance", "");
const units$ = bindValue<boolean>(CHANNEL, "RoadEngineerUseUnits", false);
const distanceDecimals$ = bindValue<number>(CHANNEL, "RoadDistanceDecimals", 2);
const angleDecimals$ = bindValue<number>(CHANNEL, "RoadAngleDecimals", 2);
const preciseFloating$ = bindValue<boolean>(CHANNEL, "RoadPreciseFloatingLabels", false);
const labelFontPercent$ = bindValue<number>(CHANNEL, "RoadLabelFontPercent", 100);
const positionSet$ = bindValue<boolean>(CHANNEL, "RoadEngineerPositionSet", false);
const offsetX$ = bindValue<number>(CHANNEL, "RoadEngineerOffsetX", 0);
const offsetY$ = bindValue<number>(CHANNEL, "RoadEngineerOffsetY", 0);

const byte = (v: number) => Math.round(Math.max(0, Math.min(1, Number.isFinite(v) ? v : 0)) * 255);
const cssColor = (r: number, g: number, b: number, a: number) => "rgba(" + byte(r) + "," + byte(g) + "," + byte(b) + "," + Math.max(0, Math.min(1, Number.isFinite(a) ? a : 1)) + ")";

const nativeBackground$ = bindValue<boolean>(CHANNEL, "RoadBadgeNativeBackground", false);
const PANEL_WIDTH = 200;
type PickerDirection = "up" | "down";

export const RoadEngineerEntry = ({ cityPanel = false }: { cityPanel?: boolean }) => {
    const active = useValue(active$);
    const rulerOpen = useValue(rulerPanelOpen$);
    const pinned = useValue(settingsPinned$);
    const textR = useValue(textR$);
    const textG = useValue(textG$);
    const textB = useValue(textB$);
    const r = useValue(badgeR$);
    const g = useValue(badgeG$);
    const b = useValue(badgeB$);
    const a = useValue(badgeA$);
    // Game and Editor share the document. Do not remove the shared setting
    // when either root unmounts. The stylesheet provides the initial default.
    useEffect(() => {
        document.documentElement.style.setProperty("--cen-road-badge-color", cssColor(r, g, b, a));
    }, [r, g, b, a]);

    useEffect(() => {
        document.documentElement.style.setProperty("--cen-road-text-color", cssColor(textR, textG, textB, 1));
    }, [textR, textG, textB]);

    if (rulerOpen) return <MeasurePanel />;
    return active || pinned ? <RoadEngineerPanel cityPanel={cityPanel} badge={{ r, g, b, a }} textColor={{ r: textR, g: textG, b: textB, a: 1 }} /> : null;
};

type PanelDragStart = ReturnType<typeof usePanelDrag>["handlePanelDragStart"];

const panelHeaderDrag = (event: React.MouseEvent<HTMLDivElement>, onDrag: PanelDragStart) => {
    if (!(event.target as Element).closest("." + styles.iconButton)) onDrag(event);
};

const PanelTabs = ({ ruler, onDrag }: { ruler: boolean; onDrag: PanelDragStart }) => {
    const localize = usePanelLocalization();
    const tab = (isRuler: boolean, label: string, title: string, icon: string) => {
        const selected = ruler === isRuler;
        const select = () => {
            if (!selected) trigger(CHANNEL, isRuler ? "SelectRulerTab" : "SelectStatsTab");
        };
        return <SideTooltip tooltip={title} side="above">
            <div className={`${styles.panelTab} ${isRuler ? styles.rulerTab : ""} ${selected ? styles.panelTabSelected : ""}`}
                role="tab" tabIndex={0} aria-selected={selected} aria-label={title}
                onMouseDown={event => onDrag(event, select)}
                onKeyDown={event => {
                    if (event.key === "Enter" || event.key === " ") {
                        event.preventDefault();
                        select();
                    }
                }}>
                <span>{label}</span><img src={icon} alt="" />
            </div>
        </SideTooltip>;
    };
    return <div className={styles.panelTabs} role="tablist" aria-label="Civil Engineer">
        {tab(false, "CIV", localize("CivilEngineer.UI.RoadEngineer.PanelTitle"), statsIcon)}
        {tab(true, localize("CivilEngineer.UI.Measure.TabLabel"), localize("CivilEngineer.UI.Measure.Title"), rulerIcon)}
    </div>;
};

const PanelDragGrip = ({ dragging, onDrag }: { dragging: boolean; onDrag: PanelDragStart }) => {
    const localize = usePanelLocalization();
    return <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.DragPanel")} side="right">
        <div className={`${styles.dragGrip} ${dragging ? styles.dragging : ""}`} onMouseDown={onDrag}>
            <img src={dragGripIcon} className={styles.gripNormal} alt="" />
            <img src={dragGripHoverIcon} className={styles.gripHover} alt="" />
        </div>
    </SideTooltip>;
};

type CompactToggleProps = {
    label: string;
    checked: boolean;
    onSelect: () => void;
    disabled?: boolean;
    focusKey?: React.ComponentProps<typeof Button>["focusKey"];
};

const CompactToggle = ({ label, checked, onSelect, disabled = false, focusKey }: CompactToggleProps) =>
    <Button className={`${styles.toggle} ${styles.compactToggle} ${checked ? styles.toggleOn : ""} ${disabled ? styles.controlDisabled : ""}`}
        variant="icon" aria-label={label} aria-pressed={checked} disabled={disabled} focusKey={focusKey} onSelect={onSelect}>
        <span className={`${styles.toggleDot} ${checked ? styles.toggleDotOn : ""}`} />
    </Button>;

// Match Hover Colors' press-and-hold behavior without relying on binding latency.
const RepeatStepButton = ({ label, value, step, min, max, onChange, className, focusKey }: {
    label: string; value: number; step: number; min: number; max: number;
    onChange: (next: number) => void; className: string;
    focusKey?: React.ComponentProps<typeof Button>["focusKey"];
}) => {
    const current = useRef(value);
    useEffect(() => { current.current = value; }, [value]);
    const action = () => {
        const next = Math.max(min, Math.min(max, current.current + step));
        if (next === current.current) return false;
        current.current = next;
        onChange(next);
        return next > min && next < max;
    };
    const inactive = step < 0 ? value <= min : value >= max;
    const { select, ...mouse } = useRepeatStep(action, inactive);
    return <Button className={className} variant="icon" focusKey={focusKey}
        aria-label={label + (step < 0 ? " −" : " +")}
        disabled={inactive} {...mouse} onSelect={select}>{step < 0 ? "−" : "+"}</Button>;
};

const MeasurePanel = () => {
    const areaKind = useValue(activeAreaKind$);
    const showSettings = useValue(rulerSettingsOpen$);
    const measureActive = useValue(measureActive$);
    const areaSummary = useValue(areaSummary$);
    const showAreaTotals = useValue(areaTotals$);
    const canFillSurface = useValue(canFillSurface$);
    const surfaceFillFeedback = useValue(surfaceFillFeedback$);
    const [geometryOpen, setGeometryOpen] = useState(false);
    const [areaOptionsOpen, setAreaOptionsOpen] = useState(false);
    const [mode, setMode] = useState(0);
    const [brushSize, setBrushSize] = useState(24);
    const brushActive = useValue(surfaceBrushActive$);
    const brushStatus = useValue(surfaceBrushStatus$);
    const localize = usePanelLocalization();
    const state = useValue(measureState$);
    const pointCount = useValue(measurePointCount$);
    const maxPoints = useValue(measureMaxPoints$);
    const closed = useValue(measureClosed$);
    const [material, setMaterial] = useState(0);
    const [dockLeft, setDockLeft] = useState(true);
    const painterOpen = geometryOpen && showSettings;
    const activateMode = (next: number, selected = material) => {
        setMode(next);
        if (next === 0) trigger(CHANNEL, "SelectPainterSurface", selected);
        else if (next === 1) trigger(CHANNEL, "StartSurfaceBrush", brushSize);
        else trigger(CHANNEL, "ResumeMeasure");
    };
    const closePainter = () => {
        setGeometryOpen(false);
        if (brushActive) trigger(CHANNEL, "StopSurfaceBrush");
    };
    const area = useValue(measureArea$);
    const surface = useValue(measureSurface$);
    const snap = useValue(measureSnapNodes$);
    const slopes = useValue(measureSegmentSlopes$);
    const textR = useValue(measureTextR$);
    const textG = useValue(measureTextG$);
    const textB = useValue(measureTextB$);
    const textPercent = useValue(measureTextPercent$);
    const backgroundR = useValue(measureBackgroundR$);
    const backgroundG = useValue(measureBackgroundG$);
    const backgroundB = useValue(measureBackgroundB$);
    const backgroundA = useValue(measureBackgroundA$);
    const liveAngle = useValue(measureLiveAngle$);
    const extraHints = useValue(measureExtraHints$);
    const hideAreaMouseHints = useValue(hideAreaMouseHints$);
    const follow = useValue(measureFollowNetwork$);
    const areaEdgeLengths = useValue(areaEdgeLengths$);
    const curvedBoundary = useValue(measureCurvedBoundary$);
    const lineR = useValue(measureLineR$);
    const lineG = useValue(measureLineG$);
    const lineB = useValue(measureLineB$);
    const linePercent = Math.round(useValue(measureLineWidth$) / 0.22 * 100);
    const pointPercent = useValue(measurePointPercent$);
    const scaleWithZoom = useValue(measureGeometryScaleWithZoom$);
    const [picker, setPicker] = useState<PickerDirection | null>(null);
    const resolver = VanillaComponentResolver.instance;
    const roundButton = resolver.roundHighlightButtonTheme["button"] ?? "";
    useEffect(() => {
        document.body.classList.toggle("etkCompactPickerOpen", picker !== null);
        return () => document.body.classList.remove("etkCompactPickerOpen");
    }, [picker]);
    const saveLine = () => trigger(CHANNEL, "SaveMeasureLineStyle");
    useEffect(() => {
        if (!showSettings) {
            setPicker(null);
            closePainter();
            setAreaOptionsOpen(false);
            saveLine();
        }
    }, [showSettings]);
    const positionSet = useValue(positionSet$);
    const offsetX = useValue(offsetX$);
    const offsetY = useValue(offsetY$);
    const panelAlpha = useValue(panelOpacity$) / 100;
    const matchHC = useValue(matchHC$);
    const savePosition = useCallback((x: number, y: number) => {
        trigger(CHANNEL, "SetRoadEngineerPosition", Math.round(x), Math.round(y));
    }, []);
    const { panelElementRef, panelOffset, panelDragging, handlePanelDragStart } = usePanelDrag(
        "road", { left: 0, top: 0 }, positionSet ? { left: offsetX, top: offsetY } : null, savePosition,
        !showSettings ? false : geometryOpen || areaOptionsOpen ? undefined : true);
    const painterRef = useRef<HTMLDivElement>(null);
    useLayoutEffect(() => {
        if (!painterOpen) return;
        const place = () => {
            const rect = panelElementRef.current?.getBoundingClientRect();
            if (rect) setDockLeft(rect.left >= window.innerWidth - rect.right);
        };
        place();
        window.addEventListener("resize", place);
        return () => window.removeEventListener("resize", place);
    }, [painterOpen, panelDragging, panelElementRef]);
    const materials = [localize("CivilEngineer.UI.Measure.Concrete"), localize("CivilEngineer.UI.Measure.Grass")];
    const snapshot = useValue(measureDistance$);
    const measurement = useValue(measurementSystem$);
    const gameImperial = useGameImperialUnits();
    const imperial = measurement === 2 || (measurement === 0 && gameImperial);
    const decimals = useValue(distanceDecimals$);
    const units = useValue(units$);
    const values = snapshot ? snapshot.split("|").map(Number) : [];
    const valid = values.length === 3 && values.every(Number.isFinite);
    const distance = (v: number) => (units ? v / 8 : imperial ? v / 0.9144 : v).toFixed(decimals)
        + (units ? " U" : imperial ? " yd" : " m");
    const height = (v: number) => (!closed && v > 0 ? "+" : "") + (imperial ? v / 0.3048 : v).toFixed(decimals)
        + (imperial ? " ft" : " m");
    const areaText = (v: number) => (units ? v / 64 : imperial ? v / (0.9144 * 0.9144) : v).toFixed(decimals)
        + (units ? " U²" : imperial ? " yd²" : " m²");
    const option = (key: LocaleKey, action: number | (() => void), checked: boolean, disabled = false) =>
        <div className={`${styles.row} ${styles.measureOptionRow}`}><span className={styles.label}>{localize(key)}</span>
            <CompactToggle label={localize(key)} checked={checked} disabled={disabled}
                onSelect={() => typeof action === "number" ? trigger(CHANNEL, "ToggleMeasureOption", action) : action()} />
        </div>;
    const resetButton = (label: string, reset: () => void) =>
        <SideTooltip tooltip={label} side="right">
            <Button className={`${styles.choice} ${styles.squareControl} ${styles.measureLineReset}`} variant="icon"
                focusKey={resolver.FOCUS_DISABLED} aria-label={label} onSelect={reset}>
                <img src="Media/Game/Icons/NewUI/Reset_Button.svg" className={styles.settingIcon} alt="" />
            </Button>
        </SideTooltip>;
    const sizeStepper = (key: LocaleKey, value: number, min: number, setter: string) => {
        const label = localize(key);
        const set = (next: number) => trigger(CHANNEL, setter, next);
        return <div className={styles.measureLineRow}>
            <span className={styles.label}>{label}</span>
            <div className={styles.measureLineControls}>
                <div className={styles.measureLineStepper}>
                    <RepeatStepButton label={label} value={value} step={-10} min={min} max={300}
                        onChange={set} className={`${styles.choice} ${styles.fontStep}`} focusKey={resolver.FOCUS_DISABLED} />
                    <div className={styles.measureLineValue}><span>{value}%</span></div>
                    <RepeatStepButton label={label} value={value} step={10} min={min} max={300}
                        onChange={set} className={`${styles.choice} ${styles.fontStep}`} focusKey={resolver.FOCUS_DISABLED} />
                </div>
                {resetButton(localize("CivilEngineer.UI.Measure.ResetSize") + " " + label, () => set(100))}
            </div>
        </div>;
    };
    const liveArea = Boolean(areaSummary);
    const showNativeReading = liveArea;
    const pointsActive = areaKind === 1;
    const painterBusy = surfaceFillFeedback === "pending";
    const selectedActive = mode === 0 ? pointsActive : mode === 1 ? brushActive : measureActive;
    const painting = brushActive || (painterOpen && mode === 0 && pointsActive);
    const [preview, perimeter, squareMeters, , elevation] = areaSummary.split("|");
    const fillStatus = surfaceFillFeedback === "filled" ? "CivilEngineer.UI.Measure.SurfaceFilled"
        : surfaceFillFeedback === "failed" ? "CivilEngineer.UI.Measure.SurfaceFillFailed"
        : surfaceFillFeedback === "pending" ? "CivilEngineer.UI.Measure.SurfaceFillPending" : null;
    const nativeMetric = (key: LocaleKey, value: string) =>
        <div className={styles.row}><span className={styles.label}>{localize(key)}</span>
            <span className={styles.value}>{value}</span></div>;
    return <div ref={panelElementRef} className={styles.panel}
        style={{ transform: "translate(" + panelOffset.x + "px," + panelOffset.y + "px)",
            backgroundColor: matchHC ? "transparent" : cssColor(20 / 255, 27 / 255, 34 / 255, panelAlpha),
            backgroundImage: matchHC ? "linear-gradient(" + cssColor(39 / 255, 61 / 255, 72 / 255, panelAlpha) + "," + cssColor(29 / 255, 42 / 255, 59 / 255, panelAlpha) + ")" : "none" }}>
        <SideTooltipProvider anchorRef={panelElementRef} panelRef={panelElementRef}
            disabled={picker !== null || panelDragging} preferOppositeSide={true} adaptivePanelWidth={true}>
        <div className={styles.header} onMouseDown={event => panelHeaderDrag(event, handlePanelDragStart)}>
            <PanelTabs ruler onDrag={handlePanelDragStart} />
            <SideTooltip tooltip={localize(showSettings ? "CivilEngineer.UI.RoadEngineer.HideSettings" : "CivilEngineer.UI.RoadEngineer.ShowSettings")} side="above" align="end">
                <Button className={`${roundButton} ${styles.iconButton} ${showSettings ? styles.gearActive : ""}`} variant="icon" focusKey={resolver.FOCUS_DISABLED}
                    aria-label={localize("CivilEngineer.UI.Measure.Settings")} aria-pressed={showSettings}
                    onSelect={() => trigger(CHANNEL, "SetRulerSettingsOpen", !showSettings)}>
                    <img src={gearIconSrc} className={`${styles.icon} ${styles.gearIcon}`} alt="" />
                </Button>
            </SideTooltip>
            <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ClosePanelHint")} side="above" align="end">
                <Button className={`${roundButton} ${styles.iconButton}`} variant="icon" focusKey={resolver.FOCUS_DISABLED}
                    aria-label={localize("CivilEngineer.UI.RoadEngineer.ClosePanel")} onSelect={() => trigger(CHANNEL, "ClosePanel")}>
                    <img src={closeIconSrc} className={`${styles.icon} ${styles.closeIcon}`} alt="" />
                </Button>
            </SideTooltip>
        </div>
        <div className={styles.summary}>
            <div className={styles.measureStatus}>
                <span className={styles.measureInstruction}>{localize(brushActive ? "CivilEngineer.UI.Measure.BrushActive" : painting ? "CivilEngineer.UI.Measure.PointsActive" : !measureActive ? "CivilEngineer.UI.Measure.Paused"
                    : state === 0 ? "CivilEngineer.UI.Measure.PointA"
                    : closed ? "CivilEngineer.UI.Measure.AreaClosed"
                    : state === 2 ? "CivilEngineer.UI.Measure.Finished"
                    : pointCount === maxPoints ? "CivilEngineer.UI.Measure.PointLimit"
                    : pointCount >= 3 ? "CivilEngineer.UI.Measure.AddAreaPoints" : "CivilEngineer.UI.Measure.AddPoints")}</span>
                {!painting && pointCount > 0 && <span className={styles.measureCount}>{pointCount}/{maxPoints}</span>}
            </div>
            {!painting && <>
            {closed && <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.AreaHint")} side="left">
                <div className={styles.row}><span className={styles.measureAreaLabel}>{localize("CivilEngineer.UI.Measure.Area")}</span>
                    <span className={`${styles.value} ${styles.measureAreaValue}`}>{area && Number.isFinite(Number(area)) ? areaText(Number(area)) : "—"}</span></div>
            </SideTooltip>}
            <SideTooltip tooltip={localize(closed ? "CivilEngineer.UI.Measure.PerimeterHint" : "CivilEngineer.UI.Measure.HorizontalHint")} side="left">
                <div className={styles.row}><span className={styles.label}>{localize(closed ? "CivilEngineer.UI.Measure.Perimeter" : "CivilEngineer.UI.Measure.TotalHorizontal")}</span>
                    <span className={styles.value}>{valid ? distance(values[0]) : "—"}</span></div>
            </SideTooltip>
            <SideTooltip tooltip={localize(closed ? "CivilEngineer.UI.Measure.Perimeter3DHint" : "CivilEngineer.UI.Measure.ThreeDHint")} side="left">
                <div className={styles.row}><span className={styles.label}>{localize(closed ? "CivilEngineer.UI.Measure.Perimeter3D" : "CivilEngineer.UI.Measure.Total3D")}</span>
                    <span className={styles.value}>{valid ? distance(values[1]) : "—"}</span></div>
            </SideTooltip>
            <SideTooltip tooltip={localize(closed ? "CivilEngineer.UI.Measure.ElevationRangeHint" : "CivilEngineer.UI.Measure.ElevationChangeHint")} side="left">
                <div className={styles.row}><span className={styles.label}>{localize(closed ? "CivilEngineer.UI.Measure.ElevationRange" : "CivilEngineer.UI.Measure.ElevationChange")}</span>
                    <span className={styles.value}>{valid ? height(values[2]) : "—"}</span></div>
            </SideTooltip>
            {closed && !area && <div className={styles.measureInstruction}>{localize(curvedBoundary ? "CivilEngineer.UI.Measure.CurvedAreaUnavailable" : "CivilEngineer.UI.Measure.InvalidArea")}</div>}
            {!measureActive && !brushActive && <div className={styles.measureResumeRow}>
                    <Button className={`${styles.measureAction} ${styles.measureResumeAction}`} variant="icon" onSelect={() => trigger(CHANNEL, "ResumeMeasure")}>
                        <div className={styles.measureResumeGlow} style={{ backgroundImage: `url(${rulerActionGlow})` }} />
                        <span className={styles.measureResumeText}>{localize(areaKind ? "CivilEngineer.UI.Measure.SwitchTool"
                            : pointCount > 0 ? "CivilEngineer.UI.Measure.Resume" : "CivilEngineer.UI.Measure.Start")}</span>
                    </Button>
                </div>}
            {!brushActive && <div className={`${styles.measureActions} ${styles.measurePrimaryActions}`}>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.ClearHint")} side="left"><Button className={`${styles.measureAction} ${pointCount === 0 ? styles.controlDisabled : styles.measureActionAvailable}`} variant="icon" disabled={pointCount === 0}
                    onSelect={() => trigger(CHANNEL, "ClearMeasure")}>{localize("CivilEngineer.UI.Measure.Clear")}</Button></SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.DoneHint")} side="left"><Button className={`${styles.measureAction} ${state !== 1 || pointCount < 2 ? styles.controlDisabled : styles.measureActionAvailable}`} variant="icon" disabled={state !== 1 || pointCount < 2}
                    onSelect={() => trigger(CHANNEL, "FinishMeasure")}>{localize("CivilEngineer.UI.Measure.Done")}</Button></SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.UndoHint")} side="left"><Button className={`${styles.measureAction} ${pointCount === 0 ? styles.controlDisabled : styles.measureActionAvailable}`} variant="icon" disabled={pointCount === 0}
                    onSelect={() => trigger(CHANNEL, "UndoMeasure")}>{localize("CivilEngineer.UI.Measure.Undo")}</Button></SideTooltip>
            </div>}
            </>}
            {(areaKind !== 0 || showNativeReading) && <div className={styles.nativeMeasurement}>
                <div className={styles.measureInstruction}>
                    {localize(areaContextKeys[areaKind] ?? areaContextKeys[0])}
                    {liveArea && preview === "1" ? " · " + localize("CivilEngineer.UI.Measure.AreaPreview") : ""}
                </div>
                {showNativeReading && <>
                    {nativeMetric("CivilEngineer.UI.Measure.Area", areaText(Number(squareMeters)))}
                    {nativeMetric("CivilEngineer.UI.Measure.Perimeter", distance(Number(perimeter)))}
                    {elevation && nativeMetric("CivilEngineer.UI.Measure.ElevationRange", height(Number(elevation)))}
                </>}
            </div>}
            {showSettings && <div className={styles.measureSettings}>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.SurfaceHint")} side="right">
                    {option("CivilEngineer.UI.Measure.Surface", 0, surface)}
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.SnapNodesHint")} side="right">
                    {option("CivilEngineer.UI.Measure.SnapNodes", 1, surface && snap, !surface)}
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.FollowHint")} side="right">
                    {option("CivilEngineer.UI.Measure.FollowNetwork", 5, surface && snap && follow, !surface || !snap)}
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.SlopesHint")} side="right">
                    {option("CivilEngineer.UI.Measure.SegmentSlopes", 2, slopes)}
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.LiveAngleHint")} side="right">
                    {option("CivilEngineer.UI.Measure.LiveAngle", 4, liveAngle)}
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.ExtraHintsHint")} side="right">
                    {option("CivilEngineer.UI.Measure.ExtraHints", 7, extraHints)}
                </SideTooltip>
                <div className={styles.formatSection}>
                <div className={styles.measureLineRow}>
                    <span className={styles.label}>{localize("CivilEngineer.UI.Measure.LineColor")}</span>
                    <div className={styles.measureLineControls}>
                        <div className={styles.measureLineSwatch}><RoadColorField value={{r: lineR, g: lineG, b: lineB, a: 1}} alpha={false}
                            onChange={v => { const color = normalizeColorFieldValue(v); trigger(CHANNEL, "SetMeasureLineColor", color.r, color.g, color.b); }}
                            onPicker={direction => { setPicker(direction); if (direction === null) saveLine(); }} /></div>
                        {resetButton(localize("CivilEngineer.UI.Measure.ResetLineColor"), () => trigger(CHANNEL, "ResetMeasureLineColor"))}
                    </div>
                </div>
                <div className={styles.measureLineRow}>
                    <span className={styles.label}>{localize("CivilEngineer.UI.Measure.Text")}</span>
                    <div className={styles.measureLineControls}>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.TextSize")} side="right"><div className={styles.measureLineStepper}>
                            <RepeatStepButton label={localize("CivilEngineer.UI.Measure.TextSize")} value={textPercent} step={-10} min={70} max={200}
                                onChange={next => trigger(CHANNEL, "SetMeasureTextPercent", next)}
                                className={`${styles.choice} ${styles.fontStep}`} focusKey={resolver.FOCUS_DISABLED} />
                            <div className={styles.measureLineValue}><span>{textPercent}%</span></div>
                            <RepeatStepButton label={localize("CivilEngineer.UI.Measure.TextSize")} value={textPercent} step={10} min={70} max={200}
                                onChange={next => trigger(CHANNEL, "SetMeasureTextPercent", next)}
                                className={`${styles.choice} ${styles.fontStep}`} focusKey={resolver.FOCUS_DISABLED} />
                        </div></SideTooltip>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.TextColor")} side="right"><div className={styles.measureLineSwatch}><RoadColorField value={{r: textR, g: textG, b: textB, a: 1}} alpha={false}
                            onChange={v => { const color = normalizeColorFieldValue(v); trigger(CHANNEL, "SetMeasureTextColor", color.r, color.g, color.b); }}
                            onPicker={direction => { setPicker(direction); if (direction === null) saveLine(); }} /></div></SideTooltip>
                        {resetButton(localize("CivilEngineer.UI.Measure.ResetSize") + " " + localize("CivilEngineer.UI.Measure.TextColor"),
                            () => trigger(CHANNEL, "ResetMeasureTextStyle"))}
                    </div>
                </div>
                <div className={styles.measureLineRow}>
                    <span className={styles.label}>{localize("CivilEngineer.UI.Measure.Background")}</span>
                    <div className={styles.measureLineControls}>
                        <div className={styles.measureOpacityValue}><span>{Math.round(backgroundA * 100)}%</span></div>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.BackgroundColor")} side="right"><div className={styles.measureLineSwatch}><RoadColorField value={{r: backgroundR, g: backgroundG, b: backgroundB, a: backgroundA}} alpha={true}
                            onChange={v => { const color = normalizeColorFieldValue(v); trigger(CHANNEL, "SetMeasureBackgroundColor", color.r, color.g, color.b, color.a); }}
                            onPicker={direction => { setPicker(direction); if (direction === null) saveLine(); }} /></div></SideTooltip>
                        {resetButton(localize("CivilEngineer.UI.Measure.ResetSize") + " " + localize("CivilEngineer.UI.Measure.BackgroundColor"),
                            () => trigger(CHANNEL, "ResetMeasureBackgroundColor"))}
                    </div>
                </div>
                {sizeStepper("CivilEngineer.UI.Measure.LineThickness", linePercent, 10, "SetMeasureLineWidthPercent")}
                {sizeStepper("CivilEngineer.UI.Measure.PointSize", pointPercent, 0, "SetMeasurePointPercent")}
                <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.GeometryZoomHint")} side="right">
                    {option("CivilEngineer.UI.Measure.GeometryZoom", () => trigger(CHANNEL, "SetMeasureGeometryScaleWithZoom", !scaleWithZoom), scaleWithZoom)}
                </SideTooltip>
                </div>
                <div className={styles.geometrySection}>
                    <Button className={`${styles.measureAction} ${styles.painterLauncher}`} variant="icon"
                        focusKey={resolver.FOCUS_DISABLED} aria-expanded={areaOptionsOpen} onSelect={() => setAreaOptionsOpen(!areaOptionsOpen)}>
                        <span>{localize("CivilEngineer.UI.Measure.AreaSettings")}</span><img src={chevronDownIcon} className={styles.profileArrow} alt="" />
                    </Button>
                    {areaOptionsOpen && <div className={styles.geometryPanel}>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.AreaEdgeLengthsHint")} side="right">
                            {option("CivilEngineer.UI.Measure.AreaEdgeLengths", 6, areaEdgeLengths)}
                        </SideTooltip>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.AreaTotalsHint")} side="right">
                            {option("CivilEngineer.UI.Measure.AreaTotals", 8, showAreaTotals)}
                        </SideTooltip>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Measure.HideAreaMouseHintsHint")} side="right">
                            {option("CivilEngineer.UI.Measure.HideAreaMouseHints", 9, hideAreaMouseHints)}
                        </SideTooltip>
                    </div>}
                    <div className={styles.geometryActions}>
                        <Button className={`${styles.measureAction} ${styles.painterLauncher}`} variant="icon"
                            focusKey={resolver.FOCUS_DISABLED} aria-expanded={painterOpen} onSelect={() => { if (painterOpen) closePainter(); else { setGeometryOpen(true); activateMode(0); } }}>
                            <img src="Media/Game/Icons/SurfaceAreaTool.svg" className={styles.icon} alt="" />
                            <span>{localize("CivilEngineer.UI.Measure.Painter")}</span>
                            <img src={chevronDownIcon} className={styles.profileArrow} alt="" />
                        </Button>
                    </div>
                </div>
            </div>}
        </div>
        <div className={styles.footer}>
            {showSettings && <Button className={`${styles.resetButton} ${styles.hideSettingsButton}`} variant="icon" focusKey={resolver.FOCUS_DISABLED}
                onSelect={() => trigger(CHANNEL, "SetRulerSettingsOpen", false)}>{localize("CivilEngineer.UI.RoadEngineer.HideSettings")}</Button>}
            <PanelDragGrip dragging={panelDragging} onDrag={handlePanelDragStart} />
        </div>
        {painterOpen && <div ref={painterRef} className={styles.painterPanel}
            style={dockLeft ? { right: "100%" } : { left: "100%" }}>
            <SideTooltipProvider anchorRef={painterRef} panelRef={painterRef} disabled={panelDragging || picker !== null}
                adaptivePanelWidth={true} preferOppositeSide={true}>
                <div className={styles.row}>
                    <span className={styles.value}>{localize("CivilEngineer.UI.Measure.Painter")}</span>
                    <Button className={`${roundButton} ${styles.iconButton}`} variant="icon" focusKey={resolver.FOCUS_DISABLED}
                        aria-label={localize("CivilEngineer.UI.RoadEngineer.ClosePanelHint")} onSelect={closePainter}>
                        <img src={closeIconSrc} className={`${styles.icon} ${styles.closeIcon}`} alt="" />
                    </Button>
                </div>
                <div className={styles.painterModes}>
                    {(["CivilEngineer.UI.Measure.PainterPoints", "CivilEngineer.UI.Measure.PainterBrush", "CivilEngineer.UI.Measure.PainterRuler"] as const).map((name, index) =>
                        <Button key={name} className={`${styles.measureAction} ${styles.painterMode} ${mode === index && selectedActive ? styles.painterModeActive : ""}`}
                            variant="icon" disabled={painterBusy} aria-pressed={mode === index && selectedActive}
                            onSelect={() => activateMode(index)}>{localize(name)}</Button>)}
                </div>
                <div className={styles.row}>
                    <span>{localize("CivilEngineer.UI.Measure.AreaSurface")}</span>
                    <Dropdown alignment="right" theme={{ ...resolver.commonDropdownTheme, dropdownToggle: styles.materialToggle,
                        label: styles.profileLabel, dropdownMenu: styles.profileMenu,
                        dropdownItem: styles.profileItem, scrollable: styles.profileScroll }}
                        content={materials.map((name, index) =>
                            <DropdownItem key={index} value={index} selected={material === index}
                                onChange={() => { if (!painterBusy) { setMaterial(index); if (mode === 0) activateMode(0, index); } }}>
                                <span className={styles.profileItemContent}>{name}</span></DropdownItem>)}>
                        <DropdownToggle className={styles.materialToggle} tooltip={materials[material]} showHint={true}
                            aria-label={materials[material]}><span>{materials[material]}</span>
                            <img src={chevronDownIcon} className={styles.profileArrow} alt="" />
                        </DropdownToggle>
                    </Dropdown>
                </div>
                {mode === 1 && <div className={styles.row}>
                    <span>{localize("CivilEngineer.UI.Measure.BrushSize")}</span>
                    <div className={styles.measureLineStepper}>
                        <Button className={styles.fontStep} variant="icon" disabled={brushSize <= 16 || brushStatus === "drawing" || painterBusy}
                            onSelect={() => { setBrushSize(brushSize - 8); trigger(CHANNEL, "SetSurfaceBrushSize", brushSize - 8); }}>−</Button>
                        <span className={styles.measureLineValue}>{brushSize} m</span>
                        <Button className={styles.fontStep} variant="icon" disabled={brushSize >= 64 || brushStatus === "drawing" || painterBusy}
                            onSelect={() => { setBrushSize(brushSize + 8); trigger(CHANNEL, "SetSurfaceBrushSize", brushSize + 8); }}>+</Button>
                    </div>
                </div>}
                {!selectedActive && <Button className={`${styles.measureAction} ${styles.measureActionAvailable}`}
                    variant="icon" onSelect={() => activateMode(mode)}>{localize("CivilEngineer.UI.Measure.PainterActivate")}</Button>}
                {mode !== 0 && selectedActive && <div className={styles.painterModes}>
                    {mode === 1 && <Button className={styles.measureAction} variant="icon" disabled={painterBusy}
                        onSelect={() => trigger(CHANNEL, "ClearSurfaceBrush")}>{localize("CivilEngineer.UI.Measure.Clear")}</Button>}
                    <Button className={`${styles.measureAction} ${canFillSurface ? styles.measureActionAvailable : styles.controlDisabled}`}
                        variant="icon" disabled={!canFillSurface} onSelect={() => trigger(CHANNEL, "FillSurface", material)}>
                        {localize("CivilEngineer.UI.Measure.FillSurface")}
                    </Button>
                </div>}
                <div className={styles.painterHint} role="status">
                    {mode === 0 ? localize(pointsActive ? "CivilEngineer.UI.Measure.PainterPointsHint" : "CivilEngineer.UI.Measure.PainterInactive")
                        : !selectedActive ? localize("CivilEngineer.UI.Measure.PainterInactive")
                        : fillStatus ? localize(fillStatus)
                        : mode === 1 ? localize(brushStatus === "ready" ? "CivilEngineer.UI.Measure.BrushReady"
                            : brushStatus === "invalid" ? "CivilEngineer.UI.Measure.BrushInvalid" : "CivilEngineer.UI.Measure.BrushHint")
                        : !closed ? localize("CivilEngineer.UI.Measure.ClosePoints")
                        : !canFillSurface ? localize("CivilEngineer.UI.Measure.InvalidFill") : localize("CivilEngineer.UI.Measure.SurfaceFillHint")}
                </div>
            </SideTooltipProvider>
        </div>}
        </SideTooltipProvider>
    </div>;
};

// One compact, non-interactive label per sufficiently separated visible segment.
export const RulerLabels = () => {
    const localize = usePanelLocalization();
    const active = useValue(measureActive$);
    const extraHints = useValue(measureExtraHints$);
    const state = useValue(measureState$);
    const count = useValue(measurePointCount$);
    const maxPoints = useValue(measureMaxPoints$);
    const closed = useValue(measureClosed$);
    const hint = active && extraHints
        ? localize(closed || state === 2 ? "CivilEngineer.UI.Measure.ClearToStart"
            : state === 0 ? "CivilEngineer.UI.Measure.PointA"
            : count >= maxPoints ? "CivilEngineer.UI.Measure.PointLimit"
            : count >= 3 ? "CivilEngineer.UI.Measure.AddAreaPoints" : "CivilEngineer.UI.Measure.AddPoints")
        : "";
    const rulerSnapshot = useValue(measureLabels$);
    const areaSnapshot = useValue(areaEdgeLabel$);
    const showSlopes = useValue(measureSegmentSlopes$);
    const nativeEdges = useValue(areaEdgeLengths$);
    const nativeArea = useValue(areaTotals$);
    const brushActive = useValue(surfaceBrushActive$);
    const snapshot = brushActive ? "" : active ? rulerSnapshot : areaSnapshot;
    const slopes = active && showSlopes;
    const textR = useValue(measureTextR$);
    const textG = useValue(measureTextG$);
    const textB = useValue(measureTextB$);
    const backgroundR = useValue(measureBackgroundR$);
    const backgroundG = useValue(measureBackgroundG$);
    const backgroundB = useValue(measureBackgroundB$);
    const backgroundA = useValue(measureBackgroundA$);
    const backgroundColor = cssColor(backgroundR, backgroundG, backgroundB, backgroundA);
    const textColor = cssColor(textR, textG, textB, 1);
    const units = useValue(units$);
    const measurement = useValue(measurementSystem$);
    const gameImperial = useGameImperialUnits();
    const fontPercent = useValue(measureTextPercent$);
    const zoomScale = useValue(measureZoomScale$);
    const precise = useValue(preciseFloating$);
    const decimals = useValue(distanceDecimals$);
    const imperial = measurement === 2 || (measurement === 0 && gameImperial);
    if (!snapshot && !hint) return null;
    return <div className={styles.rulerLabelOverlay} aria-hidden="true">
        {hint && <div className={styles.rulerExtraHint}>{hint}</div>}
        {snapshot.split(";").filter(Boolean).map(segment => {
        const [id, x, y, meters, slope] = segment.split("|").map(Number);
        if (![id, x, y, meters].every(Number.isFinite) || x < 0 || x > 1 || y < 0 || y > 1 || meters < 0) return null;
        const isArea = id === -1 || id === -2;
        if (!active && (isArea ? !nativeArea : !nativeEdges)) return null;
        const fontSize = 13 * fontPercent / 100 * Math.max(1, Math.min(1.4, zoomScale));
        if (isArea) {
            // Keep the floating readout compact; the panel retains decimal precision and perimeter.
            const areaText = (units ? meters / 64 : imperial ? meters / (0.9144 * 0.9144) : meters)
                .toFixed(0) + (units ? "\u00a0U²" : imperial ? "\u00a0yd²" : "\u00a0m²");
            const areaTitle = localize("CivilEngineer.UI.Measure.Area");
            // Allow full-width glyphs in translated titles without wrapping in Cohtml.
            const textWidth = (text: string) => Array.from(text).reduce((width, ch) =>
                width + (ch.charCodeAt(0) > 255 ? 1.05 : ch === " " || ch === "\u00a0" ? 0.32
                    : ch === "m" || ch === "w" || ch === "M" || ch === "W" ? 0.9 : 0.64), 0);
            const width = Math.ceil((textWidth(areaTitle) + textWidth(areaText)) * fontSize + 16);
            return <div key={id} className={`${styles.rulerLabel} ${styles.rulerAreaLabel}`}
                style={{ left: x * 100 + "%", top: y * 100 + "%", fontSize: fontSize + "rem", width: width + "rem", backgroundColor }}>
                <span className={styles.rulerAreaTitle}>{areaTitle}</span>
                <span className={styles.rulerAreaValue}>{areaText}</span>
            </div>;
        }
        const value = units ? meters / 8 : imperial ? meters / 0.9144 : meters;
        const distanceText = value.toFixed(precise ? decimals : 1) + (units ? "\u00a0U" : imperial ? "\u00a0yd" : "\u00a0m");
        const slopeText = Number.isFinite(slope) ? (slope > 0 ? "+" : "") + slope.toFixed(1) + "%" : "—";
        // Cohtml absolute labels need an explicit width; auto sizing can wrap
        // the unit into its own line despite white-space: nowrap.
        const width = Math.ceil(Math.max(distanceText.length * fontSize * 0.78,
            slopes ? slopeText.length * fontSize * 0.78 + fontSize + 4 : 0) + 10);
        return <div key={id} className={`${styles.rulerLabel}`}
            style={{ left: x * 100 + "%", top: y * 100 + "%", fontSize: fontSize + "rem", width: width + "rem", color: textColor, backgroundColor }}>
            <div className={styles.rulerLabelLine}>{distanceText}</div>

            {slopes && <div className={`${styles.rulerLabelLine} ${styles.rulerSlopeLine}`}>
                <img src={slopeStatus([], slope)} style={{ width: fontSize + "rem", height: fontSize + "rem" }} className={styles.rulerSlopeIcon} alt="" />
                <span>{slopeText}</span>
            </div>}
        </div>;
    })}

    </div>;
};

const useSpeedUnits = (baselineImperial: boolean) => {
    const override = useValue(speedDisplayUnits$);
    return override === 1 ? false : override === 2 ? true : baselineImperial;
};

export const ReplaceSpeedMarker = () => {
    const marker = useValue(replaceSpeedMarker$);
    const show = useValue(showReplaceSpeed$);
    const measurement = useValue(measurementSystem$);
    const gameImperial = useGameImperialUnits();
    const imperial = useSpeedUnits(measurement === 2 || (measurement === 0 && gameImperial));
    const parts = typeof marker === "string" ? marker.split("|") : [];
    const [min, max, x, y, size, replacement] = parts.map(Number);
    if (!show || parts.length !== 6 || ![min, max, x, y, size, replacement].every(Number.isFinite)
        || min <= 0 || max < min || x < 0 || x > 1 || y < 0 || y > 1) return null;
    const low = Math.round(imperial ? min / 1.609344 : min);
    const high = Math.round(imperial ? max / 1.609344 : max);
    const value = low === high ? String(low) : low + "–" + high;
    const diameter = Math.max(30, Math.min(36, size));
    const next = Math.round(imperial ? replacement / 1.609344 : replacement);
    const compare = next > 0 && (low !== next || high !== next);
    const rectangular = compare || low !== high;
    const fontSize = diameter * (rectangular ? 0.60 : 0.62);
    return <div className={`${styles.replaceSpeedMarker} ${rectangular ? styles.replaceSpeedRange : ""}`} style={{left: (x * 100) + "%", top: (y * 100) + "%", width: rectangular ? "auto" : diameter + "rem", height: diameter + "rem", fontSize: fontSize + "rem"}}>
        <span className={compare ? styles.replaceSpeedCurrent : undefined}>{value}</span>
        {compare && <><span className={styles.replaceSpeedArrow}>→</span><span className={styles.replaceSpeedNext}>{next}</span></>}
    </div>;
};

// Match feedback to this mounted row's latest request; a retained binding cannot
// flash an old confirmation when the panel reopens. No interval or idle timer.
type PresetAction = "load" | "save";
const kPresetFeedbackMs = 600;
let presetRequestSequence = 0;

const RoadPresetRow = ({ focus }: { focus: React.ComponentProps<typeof Button>["focusKey"] }) => {
    const localize = usePanelLocalization();
    const customPreset = useValue(customPreset$);
    const automaticBackup = useValue(automaticBackup$);
    const acknowledged = useValue(presetFeedback$);
    const pending = useRef<{ id: number; action: PresetAction } | null>(null);
    const timer = useRef<number | null>(null);
    const [feedback, setFeedback] = useState<PresetAction | null>(null);

    const clearTimer = useCallback(() => {
        if (timer.current !== null) {
            window.clearTimeout(timer.current);
            timer.current = null;
        }
    }, []);
    useEffect(() => () => clearTimer(), [clearTimer]);
    useEffect(() => {
        const request = pending.current;
        if (request === null || acknowledged !== request.id) return;
        pending.current = null;
        clearTimer();
        setFeedback(request.action);
        timer.current = window.setTimeout(() => {
            timer.current = null;
            setFeedback(null);
        }, kPresetFeedbackMs);
    }, [acknowledged, clearTimer]);

    const requestPreset = (action: PresetAction) => {
        if (action === "load" && !customPreset) return;
        presetRequestSequence = Math.max(presetRequestSequence, acknowledged);
        presetRequestSequence = presetRequestSequence >= 2147483647 ? 1 : presetRequestSequence + 1;
        pending.current = { id: presetRequestSequence, action };
        trigger(CHANNEL, action === "load" ? "RestoreRoadCustomPreset" : "SaveRoadCustomPreset", presetRequestSequence);
    };

    return <div className={styles.customPresetRow}>
        <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.LoadPresetHint")} side="right">
            <Button className={`${styles.resetButton} ${styles.presetSlot} ${feedback === "load" ? styles.presetFeedback : ""}`} variant="icon" focusKey={focus}
                disabled={!customPreset} onSelect={() => requestPreset("load")}>{localize(feedback === "load" ? "CivilEngineer.UI.RoadEngineer.PresetApplied" : "CivilEngineer.UI.RoadEngineer.LoadPreset")}</Button>
        </SideTooltip>
        <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.SavePresetHint")} side="right">
            <Button className={`${styles.resetButton} ${styles.presetSave} ${feedback === "save" ? styles.presetFeedback : ""}`} variant="icon" focusKey={focus}
                onSelect={() => requestPreset("save")}>{localize(feedback === "save" ? "CivilEngineer.UI.RoadEngineer.PresetSaved" : "CivilEngineer.UI.RoadEngineer.SavePreset")}</Button>
        </SideTooltip>
        <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.RestoreLastHint")} side="right">
            <Button className={`${styles.resetButton} ${styles.backupButton}`} variant="icon" focusKey={focus}
                disabled={!automaticBackup} onSelect={() => trigger(CHANNEL, "RestoreRoadAutomaticPresetBackup")}>{localize("CivilEngineer.UI.RoadEngineer.RestoreLast")}</Button>
        </SideTooltip>
    </div>;
};

const RoadEngineerPanel = ({ badge, textColor, cityPanel }: { badge: Color; textColor: Color; cityPanel: boolean }) => {
    const localize = usePanelLocalization();
    const smoothRecovery = useValue(smoothRecovery$);
    const bold = useValue(bold$);
    const quadrant = useValue(quadrant$);
    const hidden = useValue(hidden$);
    const selectedSlopeLimit = useValue(selectedSlopeLimit$);
    const showNetworkCost = useValue(showNetworkCost$);
    const showRoadSpeed = useValue(showRoadSpeed$);
    const showReplaceSpeed = useValue(showReplaceSpeed$);
    const showRoadDirection = useValue(showRoadDirection$);
    const roadSpeed = useValue(roadSpeed$);
    const invisibleNetworks = useValue(invisibleNetworks$);
    const constructionCost = useValue(constructionCost$);
    const constructionCostUnaffordable = useValue(constructionCostUnaffordable$);
    const gameLocalization = useLocalization();
    const customText = useValue(customText$);
    const nativeBackground = useValue(nativeBackground$);
    const expanded = useValue(settingsOpen$);
    const preferFullView = useValue(fullView$);
    const fullView = cityPanel && preferFullView;
    const compactViewLabel = localize("CivilEngineer.UI.RoadEngineer.CompactView");
    const viewHint = fullView ? compactViewLabel : localize("CivilEngineer.UI.RoadEngineer.FullView");
    const settingsViewportRef = useRef<HTMLDivElement>(null);
    const settingsContentRef = useRef<HTMLDivElement>(null);
    const [settingsHeight, setSettingsHeight] = useState<{ available: number; content: number } | null>(null);
    const enabled = useValue(enabled$);
    const matchHC = useValue(matchHC$);
    const panelAlpha = useValue(panelOpacity$) / 100;
    const [confirmOff, setConfirmOff] = useState(false);
    const positionSet = useValue(positionSet$);
    const offsetX = useValue(offsetX$);
    const offsetY = useValue(offsetY$);
    const [picker, setPicker] = useState<PickerDirection | null>(null);
    const savePosition = useCallback((x: number, y: number) => {
        trigger(CHANNEL, "SetRoadEngineerPosition", Math.round(x), Math.round(y));
    }, []);
    const { panelElementRef, panelOffset, panelDragging, handlePanelDragStart } = usePanelDrag(
        "road", { left: 0, top: 0 }, positionSet ? { left: offsetX, top: offsetY } : null,
        savePosition, expanded);
    useLayoutEffect(() => {
        const panel = panelElementRef.current;
        const viewport = settingsViewportRef.current;
        const content = settingsContentRef.current;
        if (!cityPanel || !expanded || panel === null || viewport === null || content === null) return;

        const fit = () => {
            const viewportHeight = viewport.getBoundingClientRect().height;
            // Keep the footer outside the scroll area, including after dragging.
            const available = Math.max(0, Math.floor(window.innerHeight - panel.getBoundingClientRect().bottom + viewportHeight));
            const contentHeight = fullView ? Math.ceil(content.getBoundingClientRect().height) : 0;
            setSettingsHeight(previous => previous?.available === available && previous.content === contentHeight
                ? previous : { available, content: contentHeight });
        };
        fit();
        const frame = window.requestAnimationFrame(fit);
        window.addEventListener("resize", fit);
        const observer = typeof ResizeObserver === "function" ? new ResizeObserver(fit) : null;
        observer?.observe(panel);
        observer?.observe(content);
        return () => {
            window.cancelAnimationFrame(frame);
            window.removeEventListener("resize", fit);
            observer?.disconnect();
        };
    }, [cityPanel, expanded, fullView, panelElementRef, panelOffset.y, showNetworkCost, showRoadSpeed, showRoadDirection, localize]);

    const course = useValue(course$);
    const engineeringAdvice = useValue(engineeringAdvice$);
    const engineeringProfile = useValue(engineeringProfile$);
    const clearance = useValue(clearance$);
    const units = useValue(units$);
    const distanceDecimals = useValue(distanceDecimals$);
    const angleDecimals = useValue(angleDecimals$);
    const preciseFloating = useValue(preciseFloating$);
    const labelFontPercent = useValue(labelFontPercent$);
    const gameImperial = useGameImperialUnits();
    const measurementSystem = useValue(measurementSystem$);
    const imperial = measurementSystem === 2 || (measurementSystem === 0 && gameImperial);
    const speedImperial = useSpeedUnits(imperial);
    const speedUnit = speedImperial ? "mph" : "kmh";
    const alternateSpeedUnit = speedImperial ? "km/h" : "mph";
    const speedLimit = localize("CivilEngineer.UI.RoadEngineer.SpeedLimit");
    const speedHint = localize("CivilEngineer.UI.RoadEngineer.SpeedLimitHint");
    const filtered = useValue(roadAngleTooltipsHidden$);
    const arcR = useValue(angleArcR$);
    const arcG = useValue(angleArcG$);
    const arcB = useValue(angleArcB$);
    const resolver = VanillaComponentResolver.instance;
    const focus = resolver.FOCUS_DISABLED;
    const roundButton = resolver.roundHighlightButtonTheme["button"] ?? "";
    const values = course.split("|").map(Number);
    const valid = course.length > 0 && values.length === 13 && values.slice(0, 5).every(Number.isFinite);
    const distance = (v: number) => (units ? v / 8 : imperial ? v / 0.9144 : v).toFixed(distanceDecimals) + (units ? " U" : imperial ? " yd" : " m");
    const vertical = (v: number) => (imperial ? v / 0.3048 : v).toFixed(distanceDecimals) + (imperial ? " ft" : " m");
    const signed = (v: number) => (v > 0 ? "+" : "") + vertical(v);
    const compassPoints = ["CivilEngineer.UI.RoadEngineer.Compass.N", "CivilEngineer.UI.RoadEngineer.Compass.NE",
        "CivilEngineer.UI.RoadEngineer.Compass.E", "CivilEngineer.UI.RoadEngineer.Compass.SE",
        "CivilEngineer.UI.RoadEngineer.Compass.S", "CivilEngineer.UI.RoadEngineer.Compass.SW",
        "CivilEngineer.UI.RoadEngineer.Compass.W", "CivilEngineer.UI.RoadEngineer.Compass.NW"] as const;
    const bearing = valid && Number.isFinite(values[6])
        ? quadrant ? quadrantBearing(values[6]) : (Number(values[6].toFixed(angleDecimals)) % 360).toFixed(angleDecimals) + "°"
        : "—";
    const compass = valid && Number.isFinite(values[6])
        ? localize(compassPoints[((Math.round(values[6] / 45) % 8) + 8) % 8])
        : "";
    const advice = engineeringAdvice.split("|");
    const adviceKnown = valid && advice.length === 5;
    const gradeAdvice = adviceKnown ? Number(advice[3]) : 0;
    const radiusAdvice = adviceKnown ? Number(advice[4]) : 0;
    const gradeStatus = valid ? engineeringStatus(engineeringProfile, values[11], gradeAdvice) : 0;
    const curveStatus = valid ? engineeringStatus(engineeringProfile, values[12], radiusAdvice) : 0;
    const adviceCase = adviceKnown ? localize(("CivilEngineer.UI.Engineering." + advice[0]) as LocaleKey) : "";
    const nativeGradeHint = localize("CivilEngineer.UI.RoadEngineer.AverageGrade") + (selectedSlopeLimit > 0 ? " " + localize("CivilEngineer.UI.RoadEngineer.SlopeLimit").replace("{0}", String(Number(selectedSlopeLimit.toFixed(2)))) : "");
    const gradeHint = engineeringProfile === 0
        ? nativeGradeHint
        : gradeAdvice > 0
            ? adviceCase + " · " + localize("CivilEngineer.UI.Engineering.Grade").replace("{0}", String(Number(Number(advice[1]).toFixed(2))))
            : localize("CivilEngineer.UI.Engineering.Unavailable") + " · " + nativeGradeHint;
    const turn = valid && Number.isFinite(values[9]) && values[9] >= 0.5
        ? values[9].toFixed(0) + "° / " + (Number.isFinite(values[10])
            ? formatMinimumRadius(values[10], imperial)
            : "—")
        : "—";
    const statusColor = (status: number) => status === 3 ? "#ff7777" : status === 2 ? "#f4dc45" : "#63db91";
    const clearanceParts = clearance.split("|").map(Number);
    const clearanceKnown = valid && clearance.length > 0 && clearanceParts.length === 2 && clearanceParts.every(Number.isFinite);
    const clearanceStatus = clearanceKnown ? clearanceParts[1] : 0;
    const curveHint = localize("CivilEngineer.UI.RoadEngineer.TurnHint")
        + (engineeringProfile !== 0 ? " · " + (radiusAdvice > 0
            ? localize("CivilEngineer.UI.Engineering.Radius").replace("{0}", (imperial ? Number(advice[2]) / 0.3048 : Number(advice[2])).toFixed(0) + (imperial ? " ft" : " m"))
            : localize("CivilEngineer.UI.Engineering.Unavailable")) : "");
    const rows = [
        ["Length", localize("CivilEngineer.UI.RoadEngineer.Length"), valid ? distance(values[0]) : "—", localize("CivilEngineer.UI.RoadEngineer.LengthHint")],
        ["Distance", localize("CivilEngineer.UI.RoadEngineer.Distance"), valid ? distance(values[1]) : "—", localize("CivilEngineer.UI.RoadEngineer.DistanceHint")],
        ["Elevation", localize("CivilEngineer.UI.RoadEngineer.Elevation"), valid ? vertical(values[2]) : "—", localize("CivilEngineer.UI.RoadEngineer.ElevationHint")],
        ["Height/depth", localize("CivilEngineer.UI.RoadEngineer.HeightDepth"), valid && Number.isFinite(values[5]) ? signed(values[5]) : "—", localize("CivilEngineer.UI.RoadEngineer.HeightDepthHint")],
        ["Relief", localize("CivilEngineer.UI.RoadEngineer.Relief"), valid ? (values[3] > 0 ? "+" : "") + vertical(values[3]) : "—", localize("CivilEngineer.UI.RoadEngineer.ReliefHint")],
        ...(clearanceKnown ? [["Clearance", localize("CivilEngineer.UI.Engineering.Clearance"), "≈" + vertical(clearanceParts[0]), localize("CivilEngineer.UI.Engineering.ClearanceHint")]] : []),
        ["Slope", localize("CivilEngineer.UI.RoadEngineer.Slope"), valid ? (values[4] > 0 ? "+" : "") + values[4].toFixed(distanceDecimals) + "%" : "—", gradeHint],
        ["Curve/R", localize("CivilEngineer.UI.RoadEngineer.TurnRadius"), turn, curveHint],
    ];
    if (showRoadSpeed) {
        const parts = typeof roadSpeed === "string" ? roadSpeed.split("|") : [];
        const [minSpeed, maxSpeed] = parts.map(Number);
        let speed = "—";
        // The binding is empty until a valid road or track speed is available.
        if (parts.length === 2 && Number.isFinite(minSpeed) && Number.isFinite(maxSpeed)
            && minSpeed > 0 && maxSpeed >= minSpeed) {
            const decimalSeparator = gameLocalization.translate("Common.DECIMAL_SEPARATOR", ".") || ".";
            const displaySpeed = (kmh: number) =>
                String(Number((speedImperial ? kmh / 1.609344 : kmh).toFixed(2))).replace(".", decimalSeparator);
            const low = displaySpeed(minSpeed);
            const high = displaySpeed(maxSpeed);
            speed = low === high ? low : low + "–" + high;
        }
        rows.push(["Speed limit", speedLimit, speed, localize("CivilEngineer.UI.RoadEngineer.SpeedLimitRowHint")]);
    }
    rows.push(["Engineering profile", localize("CivilEngineer.UI.Engineering.Profile"), "", ""]);
    if (showRoadDirection) rows.push(["Direction", localize("CivilEngineer.UI.RoadEngineer.Compass"), bearing, localize("CivilEngineer.UI.RoadEngineer.CompassHint")]);
    const setBadge = (value: Color) => {
        const c = normalizeColorFieldValue(value);
        trigger(CHANNEL, "SetRoadBadgeColor", c.r, c.g, c.b, c.a);
    };
    // Use a separate body class so HC and RE cannot remove each other's picker state.
    useEffect(() => {
        document.body.classList.toggle("etkCompactPickerOpen", picker !== null);
        return () => { document.body.classList.remove("etkCompactPickerOpen"); };
    }, [picker]);
    useEffect(() => { if (!expanded) { setPicker(null); trigger(CHANNEL, "SetRoadStyleColorEditing", false); } }, [expanded]);
    useEffect(() => { if (!enabled) setConfirmOff(false); }, [enabled]);
    const preview = <span className={styles.preview} style={{
        backgroundColor: nativeBackground ? "var(--tooltipColor)" : cssColor(badge.r, badge.g, badge.b, badge.a),
        color: customText ? cssColor(textColor.r, textColor.g, textColor.b, 1) : undefined,
    }}><img src="Media/Glyphs/Angle.svg" alt="" className={styles.previewIcon} /><span style={{ fontSize: labelFontPercent + "%", fontWeight: bold ? 700 : 400 }}>{(82.347).toFixed(filtered && preciseFloating ? angleDecimals : 0)}°</span></span>;

    const toggle = (label: string, checked: boolean, action: () => void, disabled = false) =>
        <CompactToggle label={label} checked={checked} onSelect={action} disabled={disabled} focusKey={focus} />;
    const rowToggle = (label: string, checked: boolean, action: () => void, icon: React.ReactNode, iconOnly = false) =>
        <Button className={`${styles.settingRow} ${styles.clickableSettingRow} ${iconOnly ? styles.compassToggleRow : ""}`}
            variant="icon" focusKey={focus} aria-label={label} aria-pressed={checked} onSelect={action}>
            <span className={styles.label}>{icon}{!iconOnly && label}</span>
            <div className={`${styles.toggle} ${styles.compactToggle} ${checked ? styles.toggleOn : ""}`} aria-hidden="true">
                <span className={`${styles.toggleDot} ${checked ? styles.toggleDotOn : ""}`} />
            </div>
        </Button>;
    const resetColor = (label: string, action: () => void) =>
        <SideTooltip tooltip={label} side="right"><Button className={`${styles.choice} ${styles.squareControl}`} variant="icon" focusKey={focus}
            aria-label={label} onSelect={action}><img src="Media/Game/Icons/NewUI/Reset_Button.svg" className={styles.settingIcon} alt="" /></Button></SideTooltip>;
    const choice = (label: string, selected: boolean, action: () => void, disabled = false, compact = false, wide = false) =>
        <Button className={`${styles.choice} ${(wide || label.length > 2) ? styles.wideChoice : ""} ${compact ? styles.fontStep : ""} ${selected ? styles.choiceOn : ""} ${disabled ? styles.controlDisabled : ""}`} variant="icon"
            focusKey={focus} disabled={disabled} aria-pressed={selected} onSelect={action}><span className={styles.choiceText}>{label}</span></Button>;

    return <div ref={panelElementRef} className={styles.panel}
        style={{ transform: "translate(" + panelOffset.x + "px," + panelOffset.y + "px)",
            backgroundColor: matchHC ? "transparent" : cssColor(20 / 255, 27 / 255, 34 / 255, panelAlpha),
            backgroundImage: matchHC ? "linear-gradient(" + cssColor(39 / 255, 61 / 255, 72 / 255, panelAlpha) + "," + cssColor(29 / 255, 42 / 255, 59 / 255, panelAlpha) + ")" : "none",
        }}>
        <SideTooltipProvider anchorRef={panelElementRef} panelRef={panelElementRef} panelWidthRem={PANEL_WIDTH}
            disabled={picker !== null || panelDragging || confirmOff} preferOppositeSide={true} adaptivePanelWidth={true}>
            <div className={styles.header} onMouseDown={event => panelHeaderDrag(event, handlePanelDragStart)}>
                <PanelTabs ruler={false} onDrag={handlePanelDragStart} />
                <SideTooltip tooltip={expanded ? localize("CivilEngineer.UI.RoadEngineer.HideSettings") : localize("CivilEngineer.UI.RoadEngineer.ShowSettings")} side="above" align="end">
                    <Button className={`${roundButton} ${styles.iconButton} ${expanded ? styles.gearActive : ""}`}
                        variant="icon" focusKey={focus} onSelect={() => trigger(CHANNEL, "SetRoadEngineerSettingsOpen", !expanded)}
                        aria-label={localize("CivilEngineer.UI.RoadEngineer.ShowSettings")} aria-pressed={expanded}>
                        <img src={gearIconSrc} className={`${styles.icon} ${styles.gearIcon}`} alt="" />
                    </Button>
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ClosePanelHint")} side="above" align="end">
                    <Button className={`${roundButton} ${styles.iconButton}`} variant="icon" focusKey={focus}
                        onSelect={() => trigger(CHANNEL, "ClosePanel")} aria-label={localize("CivilEngineer.UI.RoadEngineer.ClosePanel")}>
                        <img src={closeIconSrc} className={`${styles.icon} ${styles.closeIcon}`} alt="" />
                    </Button>
                </SideTooltip>
            </div>
            {confirmOff && enabled && <div className={styles.confirmBox}>
                <span className={styles.confirmTitle}>{localize("CivilEngineer.UI.RoadEngineer.ConfirmTitle")}</span>
                <span className={styles.confirmHint}>{localize("CivilEngineer.UI.RoadEngineer.ConfirmAutoOff")}</span>
                <div className={styles.confirmActions}>
                    <Button className={styles.confirmButton} variant="icon" focusKey={focus}
                        onSelect={() => setConfirmOff(false)}>{localize("CivilEngineer.UI.RoadEngineer.No")}</Button>
                    <Button className={`${styles.confirmButton} ${styles.confirmYes}`} variant="icon" focusKey={focus}
                        onSelect={() => { setConfirmOff(false); trigger(CHANNEL, "SetRoadEngineerEnabled", false); }}>{localize("CivilEngineer.UI.RoadEngineer.Yes")}</Button>
                </div>
            </div>}
            <div className={styles.summary}>
                {rows.map(([id, label, value, hint]) => id === "Engineering profile"
                    ? <div key={id} className={styles.row}>
                        <SideTooltip tooltip={localize("CivilEngineer.UI.Engineering.ProfileHint")} side="left"><span className={styles.label}>{label}</span></SideTooltip>
                        <EngineeringProfileSelector profile={engineeringProfile} />
                    </div>
                    : <SideTooltip key={id} tooltip={hint} side="left">
                    <div className={styles.row}>
                        <span className={`${styles.label} ${id === "Direction" ? styles.compass : ""}`}>
                            {id === "Clearance" && clearanceStatus > 0 &&
                                <span className={styles.adviceDot} style={{ backgroundColor: statusColor(clearanceStatus) }} />}
                            {id === "Direction" ? (compass || <img src={compassIcon} className={styles.compassPlaceholder} alt={localize("CivilEngineer.UI.RoadEngineer.Compass")} />) : label}
                        </span>
                        <span className={styles.value} style={id === "Clearance" && clearanceStatus === 3 ? { color: statusColor(3) }
                            : id === "Slope" && valid && gradeStatus >= 2 ? { color: statusColor(gradeStatus), fontWeight: 700 }
                            : id === "Curve/R" && curveStatus >= 2 && value !== "—" ? { color: statusColor(curveStatus), fontWeight: 700 } : undefined}>
                            {value}
                            {id === "Speed limit" && <Button className={styles.speedUnitButton} variant="icon"
                                focusKey={focus} aria-label={speedLimit + " (" + (speedImperial ? "mph" : "km/h") + " → " + alternateSpeedUnit + ")"}
                                onSelect={() => trigger(CHANNEL, "SetSpeedDisplayUnits", speedImperial !== imperial ? 0 : speedImperial ? 1 : 2)}>
                                <span className={styles.speedUnitText}>{speedUnit}</span>
                            </Button>}
                        </span>
                    </div>
                </SideTooltip>)}
                {showNetworkCost && <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.CostHint")} side="left">
                    <div className={styles.row}>
                        <span className={styles.label}>
                            <img className={styles.gradeIcon} src="Media/Game/Icons/Money.svg" alt="" />
                        </span>
                        <span className={styles.value} style={constructionCostUnaffordable && constructionCost >= 0 ? { color: "#ff7777" } : undefined}>
                            {constructionCost >= 0
                                ? LocalizedNumber.renderString(gameLocalization, { value: constructionCost, unit: Unit.Money, signed: false })
                                : "—"}
                        </span>
                    </div>
                </SideTooltip>}
            </div>
            <div className={styles.settings}>
                {rowToggle(localize("CivilEngineer.UI.RoadEngineer.HideRoadLabels"), hidden,
                    () => trigger(CHANNEL, "ToggleRoadLabels"), <img src={hidden ? eyeOff : eyeOn} className={styles.roadLabelEye} alt="" />)}
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.InvisibleNetworksHint")} side="right">
                    {rowToggle(localize("CivilEngineer.UI.RoadEngineer.InvisibleNetworks"), invisibleNetworks,
                        () => trigger(CHANNEL, "SetInvisibleNetworksVisible", !invisibleNetworks),
                        <img src={invisibleNetworks ? invisibleBrightIcon : invisibleIcon} className={styles.invisibleIcon} alt="" />)}
                </SideTooltip>
            </div>
            {expanded && <div className={styles.settings}>
                <div className={styles.primaryTools}>
                <SideTooltip tooltip={<><div>{localize("CivilEngineer.UI.RoadEngineer.SmartHint1")}</div><div>{localize("CivilEngineer.UI.RoadEngineer.SmartHint2")}</div></>} side="right">
                    <div className={styles.settingRow}>
                        <span>{localize("CivilEngineer.UI.RoadEngineer.SmartLabels")}</span>{toggle(localize("CivilEngineer.UI.RoadEngineer.SmartLabels"), filtered, () => trigger(CHANNEL, "ToggleRoadAngleTooltips"))}
                    </div>
                </SideTooltip>
                <SideTooltip tooltip={<><div>{localize("CivilEngineer.UI.RoadEngineer.SmoothHint1")}</div><div>{localize("CivilEngineer.UI.RoadEngineer.SmoothHint2")}</div></>} side="right">
                    <div className={`${styles.settingRow} ${styles.glideRow}`}>
                        <span>{localize("CivilEngineer.UI.RoadEngineer.SmoothMovement")}</span>{toggle(localize("CivilEngineer.UI.RoadEngineer.SmoothMovement"), filtered && smoothRecovery, () => trigger(CHANNEL, "SetRoadSmoothRecovery", !smoothRecovery), !filtered)}
                    </div>
                </SideTooltip>
                </div>
                <div className={styles.sectionDivider} />
                <div ref={settingsViewportRef} className={styles.settingsViewport}>
                <Scrollable vertical horizontal={false} trackVisibility="scrollable" className={styles.settingsScroll} style={cityPanel && settingsHeight !== null
                    ? { maxHeight: settingsHeight.available, height: fullView && settingsHeight.content > 0 ? settingsHeight.content : undefined }
                    : undefined}>
                <div className={styles.settingsContent} ref={settingsContentRef}>
                <RoadPresetRow focus={focus} />
                <div className={styles.resetRow}>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ModDefaultHint")} side="right">
                        <Button className={styles.resetButton} variant="icon" focusKey={focus}
                            onSelect={() => trigger(CHANNEL, "ResetRoadAppearance", false)}>{localize("CivilEngineer.UI.RoadEngineer.ModDefault")}</Button>
                    </SideTooltip>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.GamePresetHint")} side="right">
                        <Button className={styles.resetButton} variant="icon" focusKey={focus}
                            onSelect={() => trigger(CHANNEL, "ResetRoadAppearance", true)}>{localize("CivilEngineer.UI.RoadEngineer.GamePreset")}</Button>
                    </SideTooltip>
                </div>

                <div className={styles.sectionDivider} />
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.PreviewHint")} side="right">
                    <div className={`${styles.settingRow} ${styles.previewRow}`}><span>{localize("CivilEngineer.UI.RoadEngineer.Preview")}</span>{preview}</div>
                </SideTooltip>
                <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.LabelText")}</span><div className={styles.buttons}>
                    <RoadColorField value={customText ? textColor : {r:1,g:1,b:1,a:1}} alpha={false}
                        onChange={v => trigger(CHANNEL, "SetRoadBadgeTextColor", v.r, v.g, v.b)} onPicker={direction => { trigger(CHANNEL, "SetRoadStyleColorEditing", direction !== null); setPicker(direction); }} />
                    {resetColor(localize("CivilEngineer.UI.RoadEngineer.ResetText"), () => trigger(CHANNEL, "ResetRoadBadgeTextColor"))}
                </div></div>
                <div className={styles.settingRow}><SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.BackgroundHint")} side="right"><span>{localize("CivilEngineer.UI.RoadEngineer.Background")}</span></SideTooltip><div className={styles.buttons}>
                    <RoadColorField value={badge} alpha={true} onChange={setBadge} onPicker={direction => { trigger(CHANNEL, "SetRoadStyleColorEditing", direction !== null); setPicker(direction); }} />
                    {resetColor(localize("CivilEngineer.UI.RoadEngineer.ResetBackground"), () => trigger(CHANNEL, "ResetRoadBadgeBackground"))}
                </div></div>
                <div className={styles.settingRow}><SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ArcColor")} side="right"><span className={styles.arcAngleLabel}>{localize("CivilEngineer.UI.RoadEngineer.ArcColor")}<img src={arcAngleIcon} className={styles.arcAngleIcon} alt="" /></span></SideTooltip><div className={styles.buttons}>
                    <RoadColorField value={{r:arcR,g:arcG,b:arcB,a:1}} alpha={false}
                        onChange={v => trigger("HoverColors", "SetAngleArcColor", v.r, v.g, v.b)} onPicker={setPicker} />
                    {resetColor(localize("CivilEngineer.UI.RoadEngineer.ResetArc"), () => trigger("HoverColors", "ResetAngleArcColor"))}
                </div></div>
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ShowDecimalsHint")} side="right">
                    <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.ShowDecimals")}</span>
                        {toggle(localize("CivilEngineer.UI.RoadEngineer.ShowDecimals"), filtered && preciseFloating, () => trigger(CHANNEL, "SetRoadPreciseFloatingLabels", !preciseFloating), !filtered)}
                    </div>
                </SideTooltip>
                <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.LabelFont")}</span><div className={styles.buttons}>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.FontHint")} side="right"><div className={styles.buttons}>
                        <RepeatStepButton label={localize("CivilEngineer.UI.RoadEngineer.LabelFont")} value={labelFontPercent} step={-10} min={100} max={120}
                            onChange={next => trigger(CHANNEL, "SetRoadLabelFontPercent", next)}
                            className={`${styles.choice} ${styles.fontStep}`} focusKey={focus} />
                        <div className={styles.sizeValue}><span>{labelFontPercent}%</span></div>
                        <RepeatStepButton label={localize("CivilEngineer.UI.RoadEngineer.LabelFont")} value={labelFontPercent} step={10} min={100} max={120}
                            onChange={next => trigger(CHANNEL, "SetRoadLabelFontPercent", next)}
                            className={`${styles.choice} ${styles.fontStep}`} focusKey={focus} />
                    </div></SideTooltip>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.BoldHint")} side="right">
                        <Button className={`${styles.choice} ${styles.squareControl} ${styles.boldChoice} ${bold ? styles.choiceOn : ""}`} variant="icon" focusKey={focus} aria-pressed={bold} aria-label={localize("CivilEngineer.UI.RoadEngineer.BoldHint")} onSelect={() => trigger(CHANNEL, "ToggleRoadLabelBold")}>B</Button>
                    </SideTooltip>
                </div></div>
                <div className={styles.sectionDivider} />
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.LengthDecimalsHint")} side="right">
                    <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.LengthDecimals")}</span><div className={styles.buttons}>
                        {[0,1,2].map(n => <React.Fragment key={n}>{choice(String(n), distanceDecimals === n, () => trigger(CHANNEL, "SetRoadPrecision", false, n))}</React.Fragment>)}
                    </div></div>
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.AngleDecimalsHint")} side="right">
                    <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.AngleDecimals")}</span><div className={styles.buttons}>
                        {[0,1,2].map(n => <React.Fragment key={n}>{choice(String(n), angleDecimals === n, () => trigger(CHANNEL, "SetRoadPrecision", true, n))}</React.Fragment>)}
                    </div></div>
                </SideTooltip>
                <div className={styles.settingRow}>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.DirectionVisibilityHint")} side="right">
                        {rowToggle(localize("CivilEngineer.UI.RoadEngineer.Compass"), showRoadDirection,
                            () => trigger(CHANNEL, "SetShowRoadDirection", !showRoadDirection),
                            <img src={compassIcon} className={`${styles.arcAngleIcon} ${styles.compassSettingIcon}`} alt="" />, true)}
                    </SideTooltip>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.CompassFormatHint")} side="right">
                        <div className={styles.buttons}>
                            {choice(localize("CivilEngineer.UI.RoadEngineer.Azimuth"), !quadrant, () => { if (quadrant) trigger(CHANNEL, "ToggleRoadQuadrantBearing"); }, !showRoadDirection, false, true)}
                            {choice(localize("CivilEngineer.UI.RoadEngineer.Bearing"), quadrant, () => { if (!quadrant) trigger(CHANNEL, "ToggleRoadQuadrantBearing"); }, !showRoadDirection, false, true)}
                        </div>
                    </SideTooltip>
                </div>
                <div className={styles.primaryTools}>
                    <SideTooltip tooltip={speedHint} side="right">
                        <div className={styles.settingRow}><span>{speedLimit}</span>
                            {toggle(speedLimit, showRoadSpeed, () => trigger(CHANNEL, "SetShowRoadSpeed", !showRoadSpeed))}
                        </div>
                    </SideTooltip>
                    <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.ReplaceSpeedHint")} side="right">
                        <div className={styles.settingRow}>
                            <span>{localize("CivilEngineer.UI.RoadEngineer.ReplaceSpeed")}</span>
                            <div className={styles.buttons}><span className={styles.hoverSpeedBadge} aria-hidden="true">30</span>
                            {toggle(localize("CivilEngineer.UI.RoadEngineer.ReplaceSpeed"), showReplaceSpeed, () => trigger(CHANNEL, "SetShowReplaceSpeed", !showReplaceSpeed))}</div>
                        </div>
                    </SideTooltip>
                </div>
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.DistanceUnitsHint")} side="right">
                    <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.DistanceUnits")}</span><div className={styles.buttons}>
                        {choice(imperial ? "yd" : "m", !units, () => trigger(CHANNEL, "SetRoadEngineerUseUnits", false))}
                        {choice("U", units, () => trigger(CHANNEL, "SetRoadEngineerUseUnits", true))}
                    </div></div>
                </SideTooltip>
                <SideTooltip tooltip={localize("CivilEngineer.UI.RoadEngineer.AutoShowHint")} side="right">
                    <div className={styles.settingRow}><span>{localize("CivilEngineer.UI.RoadEngineer.AutoShowPanel")}</span>
                        {toggle(localize("CivilEngineer.UI.RoadEngineer.AutoShowPanel"), enabled, () => {
                            if (enabled) setConfirmOff(true);
                            else trigger(CHANNEL, "SetRoadEngineerEnabled", true);
                        })}
                    </div>
                </SideTooltip>

                </div>
                </Scrollable>
                </div>
            </div>}
            <div className={styles.footer}>
                {expanded && <Button className={`${styles.resetButton} ${styles.hideSettingsButton}`} variant="icon" focusKey={focus}
                    onSelect={() => trigger(CHANNEL, "SetRoadEngineerSettingsOpen", false)}>{localize("CivilEngineer.UI.RoadEngineer.HideSettings")}</Button>}
                {expanded && cityPanel && <SideTooltip tooltip={viewHint} side="right">
                    <Button className={`${styles.choice} ${styles.viewButton} ${fullView ? "" : styles.choiceOn}`} variant="icon" focusKey={focus}
                        aria-label={compactViewLabel} aria-pressed={!fullView} onSelect={() => trigger(CHANNEL, "SetRoadEngineerFullView", !fullView)}>
                        <img src={fullView ? compactViewIcon : fullViewIcon} className={styles.settingIcon} alt="" />
                    </Button>
                </SideTooltip>}
                <PanelDragGrip dragging={panelDragging} onDrag={handlePanelDragStart} />
            </div>
        </SideTooltipProvider>
    </div>;
};

const EngineeringProfileSelector = ({ profile }: { profile: number }) => {
    const localize = usePanelLocalization();
    const codes = ["Vanilla", "US", "DE", "CN", "JP", "IN"];
    const icons = ["Media/Tutorials/GameLogo.svg", flagUS, flagDE, flagCN, flagJP, flagIN];
    const tooltip = localize("CivilEngineer.UI.Engineering.ProfileHint");
    const countryKeys = ["CivilEngineer.UI.Engineering.Vanilla", "CivilEngineer.UI.Engineering.CountryUS",
        "CivilEngineer.UI.Engineering.CountryDE", "CivilEngineer.UI.Engineering.CountryCN",
        "CivilEngineer.UI.Engineering.CountryJP", "CivilEngineer.UI.Engineering.CountryIN"] as const;
    const theme = {
        ...VanillaComponentResolver.instance.commonDropdownTheme,
        dropdownToggle: styles.profileToggle,
        label: styles.profileLabel,
        dropdownMenu: styles.profileMenu,
        dropdownItem: styles.profileItem,
        scrollable: styles.profileScroll,
    };
    return <Dropdown alignment="right" theme={theme} content={[0, 1, 3, 2, 5, 4].map(index =>
        <DropdownItem key={codes[index]} value={index} selected={profile === index}
            className={profile === index ? styles.profileItemSelected : ""}
            tooltip={{
                __Type: "Game.UI.Localization.LocalizedString" as LocElementType.String,
                id: null,
                value: localize(countryKeys[index]) + " · " + (index === 0 ? localize("CivilEngineer.UI.Engineering.VanillaHint") : tooltip),
                args: null,
            }}
            onChange={value => trigger(CHANNEL, "SetEngineeringProfile", value)}>
            <span className={styles.profileItemContent}>
                <img src={icons[index]} className={styles.profileLogo} style={{marginRight: "5rem"}} alt="" />
                <span>{index === 0 ? localize("CivilEngineer.UI.Engineering.Vanilla") : codes[index]}</span>
            </span>
        </DropdownItem>)}>
        <DropdownToggle className={styles.profileToggle} tooltip={tooltip} showHint={true} aria-label={tooltip}>
            {profile === 0 ? <img src="Media/Tutorials/GameLogo.svg" className={styles.profileLogo} alt={localize("CivilEngineer.UI.Engineering.Vanilla")} />
                : <span className={styles.profileCode}>{codes[profile]}</span>}
            <img src={chevronDownIcon} className={styles.profileArrow} alt="" />
        </DropdownToggle>
    </Dropdown>;
};

// Reuse HC's visible color shell and native click target. Match HC's direction
// selection using the actual screen rectangle, not a fixed left popup.
const RoadColorField = ({ value, alpha, onChange, onPicker }: {
    value: Color; alpha: boolean; onChange: (value: Color) => void; onPicker: (direction: PickerDirection | null) => void;
}) => {
    const resolver = VanillaComponentResolver.instance;
    const ColorField = resolver.ColorField;
    const shell = useRef<HTMLDivElement>(null);
    const [hovered, setHovered] = useState(false);
    const [direction, setDirection] = useState<PickerDirection>("down");
    const updateDirection = () => {
        const rect = shell.current?.getBoundingClientRect();
        // Prefer below; use the available screen height rather than the midpoint.
        const rem = Math.max(0.65, (shell.current?.getBoundingClientRect().width ?? 20) / 20);
        const needed = (alpha ? 225 : 190) * rem + 16;
        const next = rect && window.innerHeight - rect.bottom < needed && rect.top > window.innerHeight - rect.bottom ? "up" : "down";
        setDirection(next);
        return next;
    };
    const colorStyle = compactSwatchStyle(value, hovered, true);
    return <div ref={shell} className={`${swatchStyles.guidelineColorShell} ${styles.swatch} ${hovered ? swatchStyles.guidelineColorShellHovered : ""}`}
        style={{backgroundColor: colorStyle.backgroundColor}} onMouseOver={() => { setHovered(true); updateDirection(); }}
        onMouseLeave={() => setHovered(false)} onMouseDown={updateDirection}>
        <ColorField focusKey={resolver.FOCUS_DISABLED} className={swatchStyles.guidelineColorField}
            value={value} alpha={alpha} popupDirection={direction} hexInput={true} hideHint={true}
            colorWheel={false} onChange={onChange} onOpenPicker={() => onPicker(updateDirection())}
            onClosePicker={() => onPicker(null)} />
        <span className={swatchStyles.guidelineColorPreview} style={{backgroundColor: colorStyle.backgroundColor}} aria-hidden="true" />
    </div>;
};
