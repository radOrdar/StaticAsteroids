using _Project._Code.Game.Common;
using _Project._Code.Game.Common.Service;
using _Project._Code.Game.Input;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Movement.Systems
{
    public class RotateDeltaMoveSystem : ISystem
    {
        private TimeService _timeService;

        public void Init()
        {
            _timeService = W.GetResource<TimeService>();
        }

        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            float rotateInputVal = inputEntity.Read<RotateInput>().Value;

            W.Query<All<WorldRotationAngle>>()
                .For((rotateInputVal, _timeService.DeltaTime), static (ref (float val, float dt) data, ref WorldRotationAngle rotationAngle, in RotationSpeed speed) =>
            {
                rotationAngle.Value += data.val * data.dt * speed.Value;
            });
        }
    }
}