using _Project._Code.Game.Input.Services;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Input.Systems
{
    public class InitInputSystem : ISystem
    {
        public void Init()
        {
            var inputService = new InputService();
            inputService.Initialize();
            W.SetResource(inputService);
            
            W.NewEntity<InputEntity>();
        }
    }
}