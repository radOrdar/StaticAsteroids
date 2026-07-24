using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Movement
{
    public struct MaxMoveSpeed : IComponent { public float Value; }
    public struct RotationSpeed : IComponent { public float Value; }
    public struct Velocity : IComponent { public Vector3 Value; }
    public struct Acceleration : IComponent {public Vector3 Value; }
}