using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

[BurstCompile]
public partial struct FishOffsetRandomSystem : ISystem
{
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        foreach (var (offset, rand, timer)
            in SystemAPI.Query<
                RefRW<FishOffset>,
                RefRW<FishRandom>,
                RefRW<FishTimer>>())
        {
            // Increase timer
            timer.ValueRW.Value += dt;

            if (timer.ValueRW.Value >= 5f)
            {
                // Generate new random offset
                offset.ValueRW.Value = rand.ValueRW.Value.NextFloat3(
                    new float3(-3f, -3f, -3f),
                    new float3(3f, 3f, 3f)
                );

                // Reset timer
                timer.ValueRW.Value = 0f;
            }
        }
    }
}