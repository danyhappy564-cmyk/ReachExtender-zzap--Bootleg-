using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using ReachExtender.Patches;
using UnityEngine;

namespace ReachExtender {
    [BepInPlugin("Mattdokn.ReachExtender", "ReachExtender", "2.0.0")]
    public class ReachExtenderPlugin : BasePlugin {

        public static ConfigEntry<float> InteractionDistance;
        public static ConfigEntry<float> DoorInteractionDistance;
        public static ConfigEntry<float> BelowFloorMaxLootDistance;
        public static float DistanceFromWallSquared;

        public static ConfigEntry<float> SphereCastRadius;
        public static ConfigEntry<bool> ShowSphereCastDebug;

        public static GameObject Sphere;

        private static bool _dirty = true;

        public override void Load() {
            InteractionDistance = Config.Bind("Loot Distances", "Loot/Container Interaction Distance", 2f, new ConfigDescription("Default Value is 1.3", new AcceptableValueRange<float>(0f, 20f)));
            DoorInteractionDistance = Config.Bind("Door Distances", "Door Interaction Distance", 1f, new ConfigDescription("Default Value is 1", new AcceptableValueRange<float>(0f, 5f)));
            BelowFloorMaxLootDistance = Config.Bind("Loot Distances", "How far to reach below floors to loot.", 0.75f, new ConfigDescription("Set to 0 to disable feature.", new AcceptableValueRange<float>(0f, 5f)));
            SphereCastRadius = Config.Bind("Sphere Casting", "Sphere Cast Radius.", 0.1f, new ConfigDescription("Set to 0 to disable feature.", new AcceptableValueRange<float>(0f, 2f)));
            ShowSphereCastDebug = Config.Bind("Sphere Casting", "Show debug sphere.", false, new ConfigDescription("Shows the radius of the sphere used for casting."));

            Config.SettingChanged += (_, _) => _dirty = true;

            new InteractionRaycastPatch().Enable();
        }

        // EFTHardSettings is a Unity asset that is not ready while plugins load, so the distances are written by the
        // first raycast that needs them, and again after a setting changes.
        internal static void ApplyDistances(EFTHardSettings settings) {
            if (!_dirty) return;
            settings.LOOT_RAYCAST_DISTANCE = InteractionDistance.Value;
            settings.DOOR_RAYCAST_DISTANCE = DoorInteractionDistance.Value;
            DistanceFromWallSquared = BelowFloorMaxLootDistance.Value * BelowFloorMaxLootDistance.Value;
            _dirty = false;
        }
    }
}
