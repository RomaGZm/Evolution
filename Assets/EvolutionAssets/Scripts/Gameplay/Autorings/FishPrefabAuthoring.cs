using UnityEngine;
using Unity.Entities;

/// <summary>
/// Marks a GameObject as a fish prefab for DOTS spawning.
/// </summary>
public class FishPrefabAuthoring : MonoBehaviour
{
}

/// <summary>
/// Baker converts this GameObject into an entity prefab.
/// </summary>
public class FishPrefabBaker : Baker<FishPrefabAuthoring>
{
    public override void Bake(FishPrefabAuthoring authoring)
    {
        // Convert this GameObject into an Entity prefab
        Entity prefab = GetEntity(TransformUsageFlags.Renderable);

        // Mark prefab with a tag so spawner can identify it
        AddComponent<FishPrefabTag>(prefab);
    }
}
