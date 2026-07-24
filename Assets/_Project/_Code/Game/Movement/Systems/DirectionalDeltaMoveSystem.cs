using _Project._Code.Game.Common;
using _Project._Code.Game.Common.Service;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Movement.Systems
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
            foreach (var entity in W.Query<All<Velocity>>().Entities())
            {
                entity.Mut<WorldPosition>().Value += _timeService.DeltaTime * entity.Read<Velocity>().Value;
            }
        }
    }
}