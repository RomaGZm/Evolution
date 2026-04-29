using Unity.Entities;
using Unity.Mathematics;

public struct FishDirection : IComponentData
{
    public float3 Value;
}

public struct FishSpeed : IComponentData
{
    public float Value;
}
public struct FishOffset : IComponentData
{
    public float3 Value;
}

public struct FishAreaRef : IComponentData
{
    public Entity AreaEntity;
}
public struct FishAreaData : IComponentData
{
    public float3 Center;    
    public float3 HalfSize;   
}
public struct FishPrefabTag : IComponentData { }
/// <summary>
/// Component storing spawn parameters.
/// </summary>
public struct FishSpawner : IComponentData
{
    public Entity Prefab;
    public int Count;
    public Entity AreaEntity;
    
}
public struct FishLeader : IComponentData
{
    public float3 Target;
    public float Speed;
    public float Timer;
    public float ChangeInterval;
    public Entity AreaEntity;  
}
public struct PathFollowState : IComponentData
{
    public int CurrentIndex;
    public float Speed;
}

public struct FishRandom : IComponentData
{
    public Unity.Mathematics.Random Value;
}

public struct FishTimer : IComponentData
{
    public float Value;
}

