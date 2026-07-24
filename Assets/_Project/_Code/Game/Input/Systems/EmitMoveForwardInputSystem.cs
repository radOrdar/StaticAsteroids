using _Project._Code.Game.Common;
using _Project._Code.Game.Input.Services;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Input.Systems
{
    public class EmitMoveForwardInputSystem : ISystem
    {
        private InputService _inputService;
        
        public void Init()
        {
            _inputService = W.GetResource<InputService>();
        }

        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);

            inputEntity.SetHas<IsMoveForwardInput>(_inputService.IsFireEnginePressed());
        }
    }
}