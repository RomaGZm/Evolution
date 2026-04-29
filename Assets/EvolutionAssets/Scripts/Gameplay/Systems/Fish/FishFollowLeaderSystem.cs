using Unity.Burst;
using Unity.Entities;
using Unity.Entities.UniversalDelegates;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct FishFollowLeaderSystem : ISystem
{
    private float timeCounter;
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;
        
        // Получаем лидера
        Entity leader = SystemAPI.GetSingletonEntity<FishLeader>();
        float3 leaderPos = SystemAPI.GetComponent<LocalTransform>(leader).Position;

        foreach (var (transform, dir, speed, offset)
            in SystemAPI.Query<RefRW<LocalTransform>, RefRW<FishDirection>, RefRO<FishSpeed>, RefRW<FishOffset>>())
        {

            float3 targetPos = leaderPos + offset.ValueRO.Value;
            float3 toTarget = targetPos - transform.ValueRW.Position;

            if (math.lengthsq(toTarget) < 0.0001f)
                continue;
                   

            float3 targetDir = math.normalize(toTarget);

            // Текущий rotation сущности
            quaternion currentRot = transform.ValueRW.Rotation;
            // Куда нужно смотреть
            quaternion targetRot = quaternion.LookRotationSafe(targetDir, math.up());

            // Максимальный поворот за секунду (в радианах)
            float maxRadians = math.radians(180f) * dt;

            // Плавный поворот
            quaternion newRot = math.slerp(currentRot, targetRot, math.saturate(maxRadians));

            // Сохраняем rotation
            transform.ValueRW.Rotation = newRot;

            // Вычисляем новый forward из rotation
            float3 newForward = math.mul(newRot, new float3(0, 0, 1));
            dir.ValueRW.Value = newForward;

            // Движение вперёд
            transform.ValueRW.Position += newForward * speed.ValueRO.Value * dt;
        }
    }
}