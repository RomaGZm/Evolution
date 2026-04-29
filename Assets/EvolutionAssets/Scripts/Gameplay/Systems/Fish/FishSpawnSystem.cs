using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using Unity.Burst;
using UnityEngine;

[BurstCompile]
public partial struct FishSpawnSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        var ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (var (spawner, entity)
            in SystemAPI.Query<RefRO<FishSpawner>>().WithEntityAccess())
        {
            var s = spawner.ValueRO;

            // Get area data
            FishAreaData area = SystemAPI.GetComponent<FishAreaData>(s.AreaEntity);

            for (int i = 0; i < s.Count; i++)
            {

                Entity fish = ecb.Instantiate(s.Prefab);

                // Random spawn position within area
                float3 pos = area.Center + new float3(
                    UnityEngine.Random.Range(-area.HalfSize.x, area.HalfSize.x),
                    UnityEngine.Random.Range(-area.HalfSize.y, area.HalfSize.y),
                    UnityEngine.Random.Range(-area.HalfSize.z, area.HalfSize.z)
                );
                var rand = new Unity.Mathematics.Random((uint)(state.GlobalSystemVersion + i * 10003));

                float3 offset = rand.NextFloat3(new float3(-3f, -3f, -3f), new float3(3f, 3f, 3f));
                float randomSpeed = rand.NextFloat(1.5f, 2.5f);
                // Random direction

                float3 dir = math.normalize(UnityEngine.Random.insideUnitSphere);

                ecb.SetComponent(fish, LocalTransform.FromPosition(pos));
                ecb.AddComponent(fish, new FishDirection { Value = dir });
                ecb.AddComponent(fish, new FishAreaRef { AreaEntity = s.AreaEntity });
                ecb.AddComponent(fish, new FishOffset { Value = offset});
                ecb.AddComponent(fish, new FishSpeed { Value = randomSpeed });
                ecb.AddComponent(fish, new FishRandom { Value = rand });
                ecb.AddComponent(fish, new FishTimer { Value = 0 });
            }

            // Remove spawner so it won't spawn twice
            ecb.DestroyEntity(entity);
        }

        ecb.Playback(state.EntityManager);
    }
}