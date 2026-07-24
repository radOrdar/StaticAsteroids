using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Common.Systems
{
    public class UpdateTransformRotationSystem : ISystem
    {
        public void Update()
        {
            foreach (var entity in W.Query<All<WorldRotationAngle, TransformComponent>>().Entities())
            {
                entity.Read<TransformComponent>().Value.rotation = Quaternion.Euler(0, 0, entity.Read<WorldRotationAngle>().Value);
            }
        }
    }
}