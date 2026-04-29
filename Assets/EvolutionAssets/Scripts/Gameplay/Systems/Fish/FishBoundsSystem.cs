using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct FishBoundsSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        foreach (var (transform, dir, areaRef) in
            SystemAPI.Query<RefRW<LocalTransform>, RefRW<FishDirection>, RefRO<FishAreaRef>>())
        {
            var area = SystemAPI.GetComponent<FishAreaData>(areaRef.ValueRO.AreaEntity);

            float3 pos = transform.ValueRW.Position;
            float3 d = dir.ValueRW.Value;

            float3 min = area.Center - area.HalfSize;
            float3 max = area.Center + area.HalfSize;

            // Проверяем X
            if (pos.x < min.x || pos.x > max.x)
                d.x = -d.x;

            // Проверяем Y
            if (pos.y < min.y || pos.y > max.y)
                d.y = -d.y;

            // Проверяем Z
            if (pos.z < min.z || pos.z > max.z)
                d.z = -d.z;

            dir.ValueRW.Value = math.normalize(d);
        }
    }
}