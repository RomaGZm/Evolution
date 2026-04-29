using UnityEngine;
using Unity.Entities;

public class FishSpawnerAuthoring : MonoBehaviour
{
    public GameObject FishPrefab;
    public int Count = 100;
    public FishAreaAuthoring Area;
}

public class FishSpawnerBaker : Baker<FishSpawnerAuthoring>
{
    public override void Bake(FishSpawnerAuthoring authoring)
    {
        
        Entity spawner = GetEntity(TransformUsageFlags.None);

        // Convert FishPrefab to Entity (with Renderable)
        Entity prefab = GetEntity(authoring.FishPrefab, TransformUsageFlags.Renderable);

        // Convert zone reference
        Entity area = GetEntity(authoring.Area, TransformUsageFlags.None);
        
        AddComponent(spawner, new FishSpawner
        {
            Prefab = prefab,
            Count = authoring.Count,
            AreaEntity = area
        });
    }
}


