using _Project._Code.Game.Common.Service;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Common.Systems
{
    public class SelfDestructTimerSystem : ISystem
    {
        private TimeService _timeService;

        public void Init()
        {
            _timeService = W.GetResource<TimeService>();
        }

        public void Update()
        {
            foreach (var entity in W.Query<All<SelfDestructTimer>>().Entities())
            {
                ref float timer = ref entity.Mut<SelfDestructTimer>().Value;
                timer -= _timeService.DeltaTime;

                if (timer <= 0)
                    entity.Set<IsDestructed>();
            }
        }
    }
}