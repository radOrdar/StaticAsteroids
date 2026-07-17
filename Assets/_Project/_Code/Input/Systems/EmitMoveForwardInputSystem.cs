using _Project._Code.Input.Services;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Input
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
            W.Query<EntityIs<InputEntity>>().Any(out var inputEntity);

            ref var moveForwardInput = ref inputEntity.Mut<MoveForwardInput>();
            moveForwardInput.Value = _inputService.IsFireEnginePressed() ? 1 : 0;
        }
    }
}