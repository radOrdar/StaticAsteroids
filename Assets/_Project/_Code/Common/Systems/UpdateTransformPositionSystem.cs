using _Project._Code.Common;
using FFS.Libraries.StaticEcs;

namespace _Project._Code
{
    public class UpdateTransformPositionSystem : ISystem
    {
        public void Update()
        {
            foreach (var entity in W.Query<All<WorldPosition, TransformComponent>>().Entities())
            {
                entity.Read<TransformComponent>().Value.position = entity.Read<WorldPosition>().Value;
            }
        }
    }
}