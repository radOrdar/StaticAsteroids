using _Project._Code.Game.View;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Common
{
   public struct WorldPosition : IComponent { public Vector3 Value; }
   public struct WorldRotationAngle : IComponent { public float Value; }
   public struct ViewPrefab : IComponent { public EntityView Value; }
   public struct ViewInstance : IComponent { public EntityView Value; }
   public struct TransformComponent : IComponent { public Transform Value; }
   public struct AnimatorComponent : IComponent { public Animator Value; }
   public struct SelfDestructTimer : IComponent { public float Value; }
   public struct IsDestructed : ITag { }
}