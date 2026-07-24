using _Project._Code.Game.Common;
using FFS.Libraries.StaticEcs;
using FFS.Libraries.StaticEcs.Unity;

namespace _Project._Code.Game.Collision.Systems
{
    public class DestructOnCollisionTriggerSystem : ISystem
    {
        private EventReceiver<WT, TriggerEnter2DEntityEvent> _receiver;

        public void Init()
        {
            _receiver = W.RegisterEventReceiver<TriggerEnter2DEntityEvent>();
        }

        public void Update()
        {
            foreach (var evt in _receiver)
            {
                if (evt.Value.EntityGID.TryUnpack<WT>(out var entity))
                {
                    if (entity.IsNotDestroyed || !entity.Has<IsDestructed>())
                    {
                        entity.Set<IsDestructed>();
                    }
                }
            }
        }
    }
}