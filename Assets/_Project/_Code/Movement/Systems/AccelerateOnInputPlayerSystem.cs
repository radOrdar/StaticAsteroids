using _Project._Code.Common;
using _Project._Code.Input;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Movement.Systems
{
    public class AccelerateOnInputPlayerSystem : ISystem
    {
        public void Update()
        {
            var timeService = W.GetResource<TimeService>();
            var playerConfig = W.GetResource<StaticDataService>().GetPlayerConfig();

            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            if (!inputEntity.Has<IsMoveForwardInput>())
            {
                return;
            }
            
            W.Query<EntityIs<PlayerEntity>>().One(out var playerEntity);
            ref var moveSpeed = ref playerEntity.Mut<MoveSpeed>();
            ref var  moveDirection = ref playerEntity.Mut<MoveDirection>();
            float rotationAngle = playerEntity.Read<WorldRotationAngle>().Value;

            Vector3 currentVelocity = moveSpeed.Value * moveDirection.Value;

            Vector3 accelerationDirection = new Vector3(-Mathf.Sin(Mathf.Deg2Rad * rotationAngle), Mathf.Cos(Mathf.Deg2Rad * rotationAngle), 0);
            currentVelocity += accelerationDirection * timeService.DeltaTime * playerConfig.Acceleration;
            currentVelocity = Vector3.ClampMagnitude(currentVelocity, playerConfig.MaxSpeed);
            
            moveSpeed.Value = currentVelocity.magnitude;
            moveDirection.Value = currentVelocity.normalized;
        }
    }
}