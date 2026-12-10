using EFT;
using System.Reflection;
using UnityEngine;

namespace ReachExtender.Patches {
    class InteractionRaycastPatch : ModulePatch {
        protected override MethodBase GetTargetMethod() => typeof(GameWorld).GetMethod(nameof(GameWorld.FindInteractable));

        [PatchPrefix]
        private static bool PatchPrefix(ref GameObject __result, Ray ray, out RaycastHit hit) {
            EFTHardSettings settings = EFTHardSettings.Instance;
            ReachExtenderPlugin.ApplyDistances(settings);

            float radius = ReachExtenderPlugin.SphereCastRadius.Value;
            float distance = Mathf.Max(settings.LOOT_RAYCAST_DISTANCE, settings.PLAYER_RAYCAST_DISTANCE + settings.BEHIND_CAST);

            __result = null;
            bool found = radius == 0f
                ? PhysicsExtensions.Raycast(ray, out hit, distance, GameWorld.InteractiveLootMaskWPlayer)
                : PhysicsExtensions.SphereCast(ray, radius, out hit, distance, GameWorld.InteractiveLootMaskWPlayer);

            if (ReachExtenderPlugin.ShowSphereCastDebug.Value && radius != 0f) ShowDebugSphere(ray, radius);

            if (found) {
                GameObject target = hit.collider.gameObject;
                // Blocked by a wall or floor: still allowed when the item is close enough behind it
                if (!Physics.Linecast(ray.origin, hit.point, out RaycastHit obstructionHit, GameWorld.LootMaskObstruction)
                    || (obstructionHit.point - target.transform.position).sqrMagnitude <= ReachExtenderPlugin.DistanceFromWallSquared) {
                    __result = target;
                }
            }

            return false;
        }

        private static void ShowDebugSphere(Ray ray, float radius) {
            // Get/create sphere and move/scale it to where we want
            if (ReachExtenderPlugin.Sphere == null) {
                GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.Destroy(sphere.GetComponent<SphereCollider>());
                Material newMat = new Material(Shader.Find("Legacy Shaders/Transparent/Diffuse"));
                newMat.SetColor("_Color", new Color(1f, 0f, 0f, 0.5f));
                sphere.GetComponent<MeshRenderer>().sharedMaterial = newMat;
                ReachExtenderPlugin.Sphere = sphere;
            }

            if (PhysicsExtensions.Raycast(ray, out RaycastHit wall, Mathf.Infinity, GameWorld.LootMaskObstruction)) {
                ReachExtenderPlugin.Sphere.transform.position = ray.GetPoint(wall.distance);
                ReachExtenderPlugin.Sphere.transform.localScale = Vector3.one * (radius * 2f);
            }
        }
    }
}
