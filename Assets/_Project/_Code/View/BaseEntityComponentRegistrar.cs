using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.View
{
    public abstract class BaseEntityComponentRegistrar : MonoBehaviour
    {
        private EntityView _entityView;
        protected W.Entity Entity => _entityView.EntityGID.Unpack<WT>();

        private void Awake()
        {
            _entityView = GetComponentInParent<EntityView>();
        }

        public abstract void RegisterComponents();
    }
}