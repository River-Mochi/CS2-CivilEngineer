// <copyright file="RoadMeasurementStyle.tsx" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

import { bindValue, useValue } from "cs2/api";
import { ModuleRegistry } from "cs2/modding";
import { CHANNEL, roadMeasurementStyleActive$, roadAngleTooltipsHidden$, measurementSystem$, useGameImperialUnits } from "../panel/bindings/RoadEngineerBindings";
import { engineeringStatus, formatMinimumRadius, slopeStatus } from "../roadEngineer/RoadEngineerFormat";
import radiusRingNeutral from "../../images/radius-ring-neutral.svg";
import radiusRingYellow from "../../images/radius-ring-yellow.svg";
import radiusRingRed from "../../images/radius-ring-red.svg";

const MODULE = "game-ui/common/tooltip/tooltip-renderer/tooltip-renderer.tsx";
const NUMBER_TYPE = "Game.UI.Tooltip.NumberTooltip";
const BADGE_CLASS = "cenRoadMeasurementBadge";
const bold$ = bindValue<boolean>(CHANNEL, "RoadLabelBold", false);
const course$ = bindValue<string>(CHANNEL, "RoadEngineerCourse", "");
const engineeringAdvice$ = bindValue<string>(CHANNEL, "RoadEngineeringAdvice", "");
const engineeringProfile$ = bindValue<number>(CHANNEL, "EngineeringProfile", 0);
const units$ = bindValue<boolean>(CHANNEL, "RoadEngineerUseUnits", false);
const distanceDecimals$ = bindValue<number>(CHANNEL, "RoadDistanceDecimals", 2);
const angleDecimals$ = bindValue<number>(CHANNEL, "RoadAngleDecimals", 2);
const preciseFloating$ = bindValue<boolean>(CHANNEL, "RoadPreciseFloatingLabels", false);
const labelFontPercent$ = bindValue<number>(CHANNEL, "RoadLabelFontPercent", 100);
const customText$ = bindValue<boolean>(CHANNEL, "RoadBadgeCustomText", true);
const nativeBackground$ = bindValue<boolean>(CHANNEL, "RoadBadgeNativeBackground", false);

type WidgetData = {
  path?: string;
  props?: {
    __Type?: string;
    icon?: string;
    color?: number;
    className?: string;
    [key: string]: unknown;
  };
  [key: string]: unknown;
};

const isMeasurement = (child: WidgetData | null | undefined) => {
  const props = child?.props;
  return props?.__Type === NUMBER_TYPE
    && (props.color === undefined || props.color === 0)
    && (props.icon === "Media/Glyphs/Angle.svg"
      || props.icon === "Media/Glyphs/Length.svg"
      || props.icon === "Media/Glyphs/Slope.svg");
};

// Preserve native group positions and native row renderers. Add appearance
// classes and use native StringTooltip rows for explicit precision, U lengths,
// and one CIV Rmin row in the verified course measurement group.
export const registerRoadMeasurementStyle = (registry: ModuleRegistry) => {
  registry.extend(MODULE, "BoundTooltipGroup", (Original) => {
    const MeasurementGroup = (props: any) => {
      const active = useValue(roadMeasurementStyleActive$);
      const filtered = useValue(roadAngleTooltipsHidden$);
      const bold = useValue(bold$);
      const course = useValue(course$);
      const engineeringAdvice = useValue(engineeringAdvice$);
      const engineeringProfile = useValue(engineeringProfile$);
      const units = useValue(units$);
      const preciseFloating = useValue(preciseFloating$) && filtered;
      const labelFontPercent = useValue(labelFontPercent$);
      const selectedDistanceDecimals = useValue(distanceDecimals$);
      const selectedAngleDecimals = useValue(angleDecimals$);
      const distanceDecimals = preciseFloating ? selectedDistanceDecimals : 0;
      const angleDecimals = preciseFloating ? selectedAngleDecimals : 0;
      const gameImperial = useGameImperialUnits();
      const measurementSystem = useValue(measurementSystem$);
      const imperial = measurementSystem === 2 || (measurementSystem === 0 && gameImperial);
      const customText = useValue(customText$);
      const nativeBackground = useValue(nativeBackground$);
      if (!active) return <Original {...props} />;

      const rawChildren = props.children as WidgetData[];
      const values = course ? course.split("|").map(Number) : [];
      const validCourse = values.length === 13 && values.slice(0, 5).every(Number.isFinite);
      const advice = engineeringAdvice.split("|");
      const gradeAdvice = advice.length === 5 ? Number(advice[3]) : 0;
      const radiusAdvice = advice.length === 5 ? Number(advice[4]) : 0;
      const isCourseGroup = props.path === "tempNetEdgeStart" || props.path === "mouse" || props.path === "mochiRoadCursorMeasurements";
      const children = rawChildren.map((child) => {
        if (!isMeasurement(child) || !child.props) return child;
        const className = child.props.className;
        const styled: NonNullable<WidgetData["props"]> = {
          ...child.props,
          className: [className, BADGE_CLASS, bold ? "cenRoadFontBold" : "", nativeBackground ? "" : "cenRoadMeasurementCustomBackground", customText ? "cenRoadMeasurementCustomText" : "", labelFontPercent === 120 ? "cenRoadFont120" : labelFontPercent === 110 ? "cenRoadFont110" : ""].filter(Boolean).join(" "),
        };
        // The late CIV guide pass marks verified values with a native numeric
        // unit. This distinguishes real whole numbers from rounded game values.
        const value = styled.value;
        if (typeof value === "number" && Number.isFinite(value)) {
          let display: string | undefined;
          const guide = /^guideLineTooltip\d+$/.test(props.path);
          const course = props.path === "tempNetEdgeStart" || props.path === "mouse" || props.path === "mochiRoadCursorMeasurements";
          const recovered = guide && preciseFloating && styled.unit === "floatThreeFractions";
          if (styled.icon === "Media/Glyphs/Length.svg" && (styled.unit === "length" || recovered)) {
            if (units || measurementSystem !== 0 || (distanceDecimals > 0 && (course || recovered))) {
              const decimals = units ? (distanceDecimals > 0 ? distanceDecimals : 2)
                : course || recovered ? distanceDecimals : 0;
              const converted = units ? value / 8 : imperial ? value / 0.9144 : value;
              // U is an explicit unit choice, independent of precision.
              // Compact U retains useful fractional grid units without trailing zeros.
              const formatted = units && distanceDecimals === 0
                ? Number(converted.toFixed(decimals)).toString()
                : converted.toFixed(decimals);
              display = formatted + (units ? " U" : imperial ? " yd" : " m");
            }
          } else if (styled.icon === "Media/Glyphs/Angle.svg" && recovered && angleDecimals > 0) {
            display = value.toFixed(angleDecimals) + "°";
          }
          if (display !== undefined) {
            // Same native StringTooltip renderer used by the existing U option.
            // Do not use FloatTwoFractions: vanilla rounds magnitudes >=100
            // to integers even with that unit.
            return { ...child, props: { ...styled,
              __Type: "Game.UI.Tooltip.StringTooltip",
              value: { __Type: "Game.UI.Localization.LocalizedString",
                id: null, value: display, args: null },
            } };
          }
        }
        if (styled.icon === "Media/Glyphs/Slope.svg" && isCourseGroup && validCourse) {
          const gradeValues = values.slice();
          gradeValues[11] = engineeringStatus(engineeringProfile, values[11], gradeAdvice);
          styled.icon = slopeStatus(gradeValues, typeof styled.value === "number" ? styled.value : undefined);
        }
        return { ...child, props: styled };
      });

      // Put the verified course pair in a consistent order. Preserve other
      // native children and the original tooltip-group anchor.
      if (validCourse && isCourseGroup) {
        const slopeIndex = rawChildren.findIndex(child => isMeasurement(child) && child.props?.icon === "Media/Glyphs/Slope.svg");
        const lengthIndex = rawChildren.findIndex(child => isMeasurement(child) && child.props?.icon === "Media/Glyphs/Length.svg");
        if (slopeIndex >= 0 && lengthIndex >= 0 && children[slopeIndex]?.props) {
          const styledSlope = children[slopeIndex];
          const styledLength = children[lengthIndex];
          const pair: WidgetData[] = [styledSlope, styledLength];
          if (Number.isFinite(values[10]) && values[10] > 0) {
            const display = "Rmin " + formatMinimumRadius(values[10], imperial);
            const status = engineeringStatus(engineeringProfile, values[12], radiusAdvice);
            const slopeProps = styledSlope.props!;
            pair.push({
              ...styledSlope,
              path: "cenCourseRmin",
              props: {
                ...slopeProps,
                __Type: "Game.UI.Tooltip.StringTooltip",
                icon: status === 3 ? radiusRingRed : status === 2 ? radiusRingYellow : radiusRingNeutral,
                className: [slopeProps.className, status >= 1 && status <= 3 ? "cenRoadRadiusStatus" + status : ""].filter(Boolean).join(" "),
                value: { __Type: "Game.UI.Localization.LocalizedString", id: null, value: display, args: null },
              },
            });
          }
          const first = Math.min(slopeIndex, lengthIndex);
          children.splice(Math.max(slopeIndex, lengthIndex), 1);
          children.splice(first, 1, ...pair);
        }
      }

      return <Original {...props} children={children} />;
    };

    return (props: any) => {
      const path = props.path;
      if (typeof path !== "string"
        || !(path === "mouse" || path === "tempNetEdgeStart" || path === "mochiRoadCursorMeasurements" || /^guideLineTooltip\d+$/.test(path))
        || !Array.isArray(props.children)) {
        return <Original {...props} />;
      }

      return <MeasurementGroup {...props} />;
    };
  });
};
