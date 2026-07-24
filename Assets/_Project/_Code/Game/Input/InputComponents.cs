using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Input
{
    public struct IsMoveForwardInput : ITag { }
    public struct RotateInput : IComponent { public float Value; }
    public struct IsShootInput : ITag {}

}