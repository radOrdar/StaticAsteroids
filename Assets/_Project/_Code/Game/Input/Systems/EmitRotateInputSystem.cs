using _Project._Code.Game.Input.Services;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Input.Systems
{
    public class EmitRotateInputSystem : ISystem
    {
        private InputService _inputService;
        
        public void Init()
        {
            _inputService = W.GetResource<InputService>();
        }

        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().Any(out var inputEntity);

            ref var rotateInput =  ref inputEntity.Mut<RotateInput>();
            rotateInput.Value = (_inputService.IsRotateRightPressed() ? -1 : 0) + (_inputService.IsRotateLeftPressed() ? 1 : 0);
        }
    }
}