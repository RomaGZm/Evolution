using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

/// <summary>
/// Authoring component to define fish movement area.
/// </summary>
public class FishAreaAuthoring : MonoBehaviour
{
    public Vector3 Size = new Vector3(10f, 5f, 10f); // Visual size of the zone
}

/// <summary>
/// Baker converts the authoring object into a DOTS entity with FishAreaData.
/// </summary>
public class FishAreaBaker : Baker<FishAreaAuthoring>
{
    public override void Bake(FishAreaAuthoring authoring)
    {
        // Create an entity for the area
        Entity areaEntity = GetEntity(TransformUsageFlags.None);

        // Convert size to half-size
        float3 halfSize = (float3)authoring.Size * 0.5f;

        // Use GameObject world position as center
        float3 center = authoring.transform.position;

        // Add FishAreaData
        AddComponent(areaEntity, new FishAreaData
        {
            Center = center,
            HalfSize = halfSize
        });
    }
}