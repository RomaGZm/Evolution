using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

[BurstCompile]
public partial struct FishLeaderSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (transform, stateData, points)
                 in SystemAPI.Query<RefRW<LocalTransform>, RefRW<PathFollowState>, DynamicBuffer<PathPoint>>().WithAll<FishLeader>())
        {
           
            // Current target point
            var target = points[stateData.ValueRW.CurrentIndex].Position;

            // Move towards target
            float3 direction = target - transform.ValueRW.Position;
            float dist = math.length(direction);

            if (dist < 0.1f)
            {
                // Go to next point
                stateData.ValueRW.CurrentIndex++;
                if (stateData.ValueRW.CurrentIndex >= points.Length)
                    stateData.ValueRW.CurrentIndex = 0; // loop

                continue;
            }

            float3 moveDir = math.normalize(direction);
            transform.ValueRW.Position += moveDir * stateData.ValueRW.Speed * dt;

            // Smooth rotation
            quaternion lookRot = quaternion.LookRotationSafe(moveDir, math.up());
            transform.ValueRW.Rotation = math.slerp(
                transform.ValueRW.Rotation,
                lookRot,
                dt * 4f
            );
        }
    }
}
