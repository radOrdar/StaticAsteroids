using _Project._Code.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Movement.Systems
{
    public class AccelerateMoveSystem : ISystem
    {
        public void Update()
        {
            var timeService = W.GetResource<TimeService>();
            foreach (var entity in W.Query<All<Acceleration>>().Entities())
            {
                ref var velocity = ref entity.Mut<Velocity>().Value;
                velocity += entity.Read<Acceleration>().Value * timeService.DeltaTime;
                
                if (entity.Has<MaxMoveSpeed>())
                {
                    velocity = Vector3.ClampMagnitude(velocity, entity.Read<MaxMoveSpeed>().Value);    
                }
            }
        }
    }
}