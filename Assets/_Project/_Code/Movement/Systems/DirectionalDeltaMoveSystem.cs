using _Project._Code.Common;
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
            foreach (var entity in W.Query<All<MoveDirection, WorldPosition, MoveSpeed, IsDirectionalMovable>>().Entities())
            {
                entity.Mut<WorldPosition>().Value += _timeService.DeltaTime * entity.Read<MoveSpeed>().Value * entity.Read<MoveDirection>().Value;
            }
        }
    }
}