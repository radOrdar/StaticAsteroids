using _Project._Code.Common;
using _Project._Code.Input;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Movement.Systems
{
    public class DirectionalDeltaMoveSystem : ISystem
    {
        private TimeService _timeService;

        public void Init()
        {
            _timeService = W.GetResource<TimeService>();
        }

        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            float moveInputVal = inputEntity.Read<MoveForwardInput>().Value;

            foreach (var entity in W.Query<All<MoveDirection, WorldPosition, MoveSpeed>>().Entities())
            {
                entity.Mut<WorldPosition>().Value += moveInputVal * _timeService.DeltaTime * entity.Read<MoveSpeed>().Value * entity.Read<MoveDirection>().Value;
            }
        }
    }
}