using _Project._Code.Game.Common.Service;
using _Project._Code.Game.Drag.Configs;
using _Project._Code.Game.Movement;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Drag.System
{
    public class ApplyDragSystem : ISystem
    {
        public void Update()
        {
            var timeService = W.GetResource<TimeService>();
            DragConfig dragConfig = W.GetResource<StaticDataService>().GetDragConfig();
            foreach (var entity in W.Query<All<IsDraggable>>().Entities())
            {
                ref var velocity = ref entity.Mut<Velocity>().Value;
                velocity -= dragConfig.DragValue * timeService.DeltaTime * velocity;
            }
        }
    }
}