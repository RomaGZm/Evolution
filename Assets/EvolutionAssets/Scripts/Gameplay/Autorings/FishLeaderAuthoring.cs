using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class FishLeaderAuthoring : MonoBehaviour
{
    public float Speed = 2f;
    public float ChangeInterval = 2f;
    public FishAreaAuthoring Area;
    public Transform[] points;
}
public struct PathPoint : IBufferElementData
{
    public float3 Position;
}
public class FishLeaderBaker : Baker<FishLeaderAuthoring>
{
    public override void Bake(FishLeaderAuthoring authoring)
    {
        Entity leaderEntity = GetEntity(TransformUsageFlags.Dynamic);
        Entity area = GetEntity(authoring.Area, TransformUsageFlags.None);
        AddComponent(leaderEntity, new FishLeader
        {
            Speed = authoring.Speed,
            ChangeInterval = authoring.ChangeInterval,
            Timer = authoring.ChangeInterval, 
            Target = float3.zero,
            AreaEntity = area
        });
        AddComponent(leaderEntity, new PathFollowState
        {
            CurrentIndex = 0,
            Speed = 3f
        });

        // Create entity
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        // Create dynamic buffer
        var buffer = AddBuffer<PathPoint>(entity);

        // Add points from Transform[]
        foreach (var p in authoring.points)
        {
            if (p == null) continue;
            buffer.Add(new PathPoint
            {
                Position = p.position
            });
        }

    }
}