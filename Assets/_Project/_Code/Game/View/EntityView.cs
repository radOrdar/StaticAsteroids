using _Project._Code.Game.Common;
using _Project._Code.StaticEcsProviders.Events.Physics2D;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.View
{
    public class EntityView : MonoBehaviour
    {
        public EntityGID EntityGID { get; private set; }

        public void SetEntity(World<WT>.Entity entity)
        {
            EntityGID = entity.GID;
            entity.Set(new ViewInstance { Value = this });

            foreach (var componentRegistrar in GetComponentsInChildren<BaseEntityComponentRegistrar>())
            {
                componentRegistrar.RegisterComponents();
            }

            if (TryGetComponent(out WTTrigger2DEntityGID wtTrigger2DEntityGid))
            {
                wtTrigger2DEntityGid.SetEntityGID(EntityGID);
            }
        }
    }
}