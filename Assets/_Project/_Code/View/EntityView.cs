using _Project._Code.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.View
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
        }
    }
}