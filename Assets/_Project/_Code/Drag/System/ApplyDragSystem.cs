using _Project._Code.Common;
using _Project._Code.Drag.Configs;
using _Project._Code.Movement;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Drag.System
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