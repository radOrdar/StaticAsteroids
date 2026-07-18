using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Movement
{
    public struct MoveSpeed : IComponent { public float Value; }

    public struct RotationSpeed : IComponent { public float Value; }

    public struct MoveDirection : IComponent { public Vector3 Value; }

    public struct IsDirectionalMovable : ITag { }
}