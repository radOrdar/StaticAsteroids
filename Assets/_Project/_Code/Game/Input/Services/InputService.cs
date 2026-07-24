using FFS.Libraries.StaticEcs;
using UnityEngine.InputSystem;

namespace _Project._Code.Game.Input.Services
{
    public class InputService : IResource
    {
        private InputAction _rotateRightAction;
        private InputAction _fireEngineAction;
        private InputAction _rotateLeftAction;
        private InputAction _shootAction;

        public void Initialize()
        {
            _rotateRightAction = InputSystem.actions.FindAction("RotateRight");
            _rotateLeftAction = InputSystem.actions.FindAction("RotateLeft");
            _fireEngineAction = InputSystem.actions.FindAction("FireEngine");
            _shootAction = InputSystem.actions.FindAction("Shoot");
        }

        public bool IsRotateRightPressed() => _rotateRightAction.IsPressed();
        public bool IsRotateLeftPressed() => _rotateLeftAction.IsPressed();
        public bool IsFireEnginePressed() => _fireEngineAction.IsPressed();
        public bool IsShootWasPressedThisFrame() => _shootAction.WasPressedThisFrame();
    }
}