using _Project._Code.Common;
using _Project._Code.Input;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Movement.Systems
{
    public class ToggleIsMovableIfInputPlayerSystem : ISystem
    {
        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            W.Query<EntityIs<PlayerEntity>>().One(out var playerEntity);
            playerEntity.SetHas<IsDirectionalMovable>(inputEntity.Has<IsMoveForwardInput>());
        }
    }
}