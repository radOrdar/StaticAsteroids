using _Project._Code.Common;
using _Project._Code.Input;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Movement.Systems
{
    public class SetAccelerateOnInputPlayerSystem : ISystem
    {
        public void Update()
        {
            var playerConfig = W.GetResource<StaticDataService>().GetPlayerConfig();

            W.Query<EntityIs<PlayerEntity>>().One(out var playerEntity);
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            Animator animator = playerEntity.Read<AnimatorComponent>().Value;

            if (inputEntity.Has<IsMoveForwardInput>())
            {
                animator.Play("FireEngine");

                float rotationAngle = playerEntity.Read<WorldRotationAngle>().Value;
                Vector3 accelerationDirection = new Vector3(-Mathf.Sin(Mathf.Deg2Rad * rotationAngle), Mathf.Cos(Mathf.Deg2Rad * rotationAngle), 0);
                playerEntity.Set(new Acceleration { Value = accelerationDirection * playerConfig.Acceleration });
            }
            else
            {
                animator.Play("Idle");
                
                playerEntity.Delete<Acceleration>();
            }
        }
    }
}