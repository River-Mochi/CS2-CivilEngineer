// <copyright file="EngineeringReference.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Unity.Mathematics;

    // Gameplay reference cases, NOT national compliance limits.
    // Public reference examples and limitations are summarized in README.md.
    internal readonly struct EngineeringReference
    {
        internal readonly string Case;
        internal readonly float Grade;
        internal readonly float Radius;

        private EngineeringReference(string referenceCase, float grade, float radius)
        {
            Case = referenceCase;
            Grade = grade;
            Radius = radius;
        }

        // Higher unsupported speeds fall back rather than silently extrapolate.
        // MassDOT PDDG Tables 4-2 and 4-3: normal crown through 35 mph,
        // then 4% banking through 60 mph; freeway reference uses 6% banking.
        private static readonly float[] s_UsRoadRadiusFeet = { 50, 110, 200, 335, 510, 535, 715, 930, 1190, 1500 };
        private static readonly float[] s_UsHighwayRadiusFeet = { 40, 85, 145, 235, 340, 485, 645, 835, 1060, 1330, 1660, 2040, 2500 };
        private static readonly float[] s_UsLocalGrades = { 9, 8, 7, 7, 7, 7, 7, 6, 6, 5 };
        // MassDOT Tables 4-12/4-13, mountainous terrain. No freeway grade above 60 mph.
        private static readonly float[] s_UsMountainRoadGrades = { 17, 16, 15, 14, 13, 13, 12, 9, 9, 9 };
        private static readonly float[] s_ChinaSpeeds = { 20, 30, 40, 60, 80, 100, 120 };
        private static readonly float[] s_ChinaGrades = { 9, 8, 7, 6, 5, 4, 3 };
        // CJJ 37-2012, Tables 6.2.2 and 6.3.1: normal banked radii and normal grades.
        private static readonly float[] s_ChinaUrbanSpeeds = { 20, 30, 40, 50, 60, 80, 100 };
        private static readonly float[] s_ChinaUrbanGrades = { 8, 7, 6, 5.5f, 5, 4, 3 };
        private static readonly float[] s_ChinaRoadRadius = { 40, 85, 150, 200, 300, 400, 650 };
        private static readonly float[] s_ChinaHighwayRadius = { 15, 30, 60, 125, 250, 400, 650 };
        private static readonly float[] s_JapanSpeeds = { 20, 30, 40, 50, 60, 80, 100, 120 };
        private static readonly float[] s_JapanGrades = { 9, 8, 7, 6, 5, 4, 3, 2 };
        private static readonly float[] s_JapanRadius = { 15, 30, 60, 100, 150, 280, 460, 710 };

        internal static EngineeringReference Road(int profile, float kmh, bool highway, bool narrowAccess = false)
        {
            if (!math.isfinite(kmh) || kmh <= 0f) return default;
            switch (profile)
            {
                case 1:
                    float mph = kmh / 1.609344f;
                    if (mph > (highway ? 75.05f : 60.05f)) return default;
                    float[] radii = highway ? s_UsHighwayRadiusFeet : s_UsRoadRadiusFeet;
                    int i = math.clamp((int)math.ceil((mph - 0.05f) / 5f) - 3, 0, radii.Length - 1);
                    // Level terrain: local roads through 45 mph, collectors thereafter.
                    float grade = highway ? (i >= 7 ? (i < 9 ? 4f : 3f) : 0f)
                        : i < s_UsLocalGrades.Length ? s_UsLocalGrades[i] : 0f;
                    float radiusFeet = radii[i];
                    return new EngineeringReference(highway ? "USFreeway" : "USLocal", grade, radiusFeet * 0.3048f);
                case 2:
                    if (highway)
                    {
                        if (kmh <= 80.05f) return new EngineeringReference("GermanyMotorway", 6f, 280f);
                        if (kmh <= 100.05f) return new EngineeringReference("GermanyMotorway", 4.5f, 470f);
                        if (kmh <= 120.05f) return new EngineeringReference("GermanyMotorway", 4.5f, 720f);
                        if (kmh <= 130.05f) return new EngineeringReference("GermanyMotorway", 4f, 900f);
                        return default;
                    }
                    if (kmh <= 30.05f) return new EngineeringReference("GermanyUrban", 8f, 10f);
                    if (kmh <= 50.05f) return new EngineeringReference("GermanyUrbanArterial", 8f, 80f);
                    if (kmh <= 70.05f) return new EngineeringReference("GermanyUrbanArterial", 6f, 190f);
                    if (kmh <= 90.05f) return new EngineeringReference("GermanyRural", 6.5f, 300f);
                    if (kmh <= 100.05f) return new EngineeringReference("GermanyRural", 5.5f, 400f);
                    if (kmh <= 110.05f) return new EngineeringReference("GermanyRural", 4.5f, 500f);
                    return default;
                case 3:
                    int china = SpeedIndex(highway ? s_ChinaSpeeds : s_ChinaUrbanSpeeds, kmh);
                    return china < 0 ? default : new EngineeringReference(highway ? "ChinaHighway" : "ChinaRoad",
                        (highway ? s_ChinaGrades : s_ChinaUrbanGrades)[china],
                        (highway ? s_ChinaHighwayRadius : s_ChinaRoadRadius)[china]);
                case 4:
                    int japan = SpeedIndex(s_JapanSpeeds, kmh);
                    if (japan < 0) return default;
                    // MLIT Road Structure Ordinance Art. 20, Type 4 exceptional grade.
                    // Narrow low-speed access roads are a gameplay proxy, not a legal classification.
                    float japanGrade = s_JapanGrades[japan] + (!highway && narrowAccess && japan <= 2 ? 2f : 0f);
                    return new EngineeringReference("JapanRoad", japanGrade, s_JapanRadius[japan]);
                case 5:
                    if (kmh > 120.05f) return default;
                    // IRC:73-2023 Tables 3.2, 6.1/6.2 and 7.1/7.2; plain-terrain cases.
                    if (highway && kmh > 100.05f) return new EngineeringReference("IndiaExpressway", 2f, 1000f);
                    if (kmh > 100.05f) return default;
                    if (highway || kmh > 80.05f)
                        return new EngineeringReference("IndiaHighway", 2.5f, kmh <= 80.05f ? 250f : 400f);
                    if (kmh > 50.05f)
                        return new EngineeringReference("IndiaDistrict", 3.3f, kmh <= 65.05f ? 155f : 230f);
                    return new EngineeringReference("IndiaDistrict", 3.3f, kmh <= 40.05f ? 60f : 90f);
                default: return default;
            }
        }

        // Explicit player override of slope only. The chosen country's curve reference remains.
        internal static EngineeringReference MountainRoad(float kmh, bool highway, EngineeringReference reference)
        {
            if (!math.isfinite(kmh) || kmh <= 0f) return reference;
            float mph = kmh / 1.609344f;
            if (mph > 60.05f) return reference;
            int i = math.clamp((int)math.ceil((mph - 0.05f) / 5f) - 3, 0, s_UsMountainRoadGrades.Length - 1);
            float grade = highway ? (i == 7 || i == 8 ? 6f : i == 9 ? 5f : 0f) : s_UsMountainRoadGrades[i];
            return grade > 0f ? new EngineeringReference("USMountainRoad", grade, reference.Radius) : reference;
        }

        // SFMTA route examples, not universal tram limits. Preserve any existing road radius.
        // Cable cars use the tram network as a player-selected gameplay proxy.
        internal static EngineeringReference SanFranciscoTram(EngineeringReference reference, bool cableCars)
            => cableCars ? new EngineeringReference("SanFranciscoCableCar", 21f, reference.Radius)
                : new EngineeringReference("SanFranciscoTram", 9f, reference.Radius);

        // Exact track types only: mixed networks must not inherit an unrelated reference.
        internal static EngineeringReference Track(int profile, float kmh, Game.Net.TrackTypes trackType,
            bool sanFranciscoTrams, bool sanFranciscoCableCars, bool sBahnSubways)
        {
            if (profile == 0 || !math.isfinite(kmh) || kmh <= 0f) return default;
            switch (trackType)
            {
                case Game.Net.TrackTypes.Train:
                    return Train(profile, kmh);
                case Game.Net.TrackTypes.Tram:
                    return sanFranciscoTrams || sanFranciscoCableCars
                        ? SanFranciscoTram(default, sanFranciscoCableCars) : default;
                case Game.Net.TrackTypes.Subway:
                    // Passenger-only S-Bahn practice, not a general U-Bahn standard.
                    return sBahnSubways ? new EngineeringReference("SBahnSubway", 4f, 0f) : default;
                default:
                    return default;
            }
        }

        internal static EngineeringReference Train(int profile, float kmh)
        {
            // Conventional references only. Speed does not identify a native
            // high-speed rail class; above 200 km/h use native guidance alone.
            if (!math.isfinite(kmh) || kmh <= 0f || kmh > 200.05f) return default;
            switch (profile)
            {
                case 1: return new EngineeringReference("USRail", 2f, 436f);
                case 2: return new EngineeringReference("GermanyRail", 1.25f, 300f);
                case 3:
                    // NRA mixed-traffic reference table, not high-speed passenger rail.
                    if (kmh <= 80.05f) return new EngineeringReference("ChinaRail", 0.6f, 600f);
                    if (kmh <= 120.05f) return new EngineeringReference("ChinaRail", 0.6f, 1200f);
                    if (kmh <= 160.05f) return new EngineeringReference("ChinaRail", 0.6f, 2000f);
                    if (kmh <= 200.05f) return new EngineeringReference("ChinaRail", 0.6f, 3500f);
                    return default;
                case 4: return new EngineeringReference("JapanRail", 2.5f, 160f);
                // Indian Railways Construction Manual §201: new lines, 1° curve (about 1750 m).
                case 5: return kmh <= 160.05f ? new EngineeringReference("IndiaRail", 100f / 150f, 1750f) : default;
                default: return default;
            }
        }

        private static int SpeedIndex(float[] speeds, float kmh)
        {
            for (int i = 0; i < speeds.Length; i++)
                if (kmh <= speeds[i] + 0.05f) return i;
            return -1;
        }

        internal int GradeStatus(float measured) => Grade <= 0f || !math.isfinite(measured) || measured < 0f ? 0
            : measured > Grade ? 3 : measured >= Grade * 0.8f ? 2 : 1;

        internal int RadiusStatus(float measured) => Radius <= 0f || !math.isfinite(measured) || measured <= 0f ? 0
            : measured < Radius ? 3 : measured <= Radius * 1.25f ? 2 : 1;
    }
}
