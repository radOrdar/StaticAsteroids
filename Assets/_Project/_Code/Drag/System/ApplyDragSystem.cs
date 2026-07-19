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
                entity.Mut<MoveSpeed>().Value -= dragConfig.DragValue * timeService.DeltaTime * entity.Read<MoveSpeed>().Value;
            }
        }
    }
}