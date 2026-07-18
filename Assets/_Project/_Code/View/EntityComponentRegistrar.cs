using System;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.View
{
    public abstract class EntityComponentRegistrar : MonoBehaviour
    {
        private EntityView _entityView;
        protected World<WT>.Entity Entity => _entityView.EntityGID.Unpack<WT>();

        private void Awake()
        {
            _entityView = GetComponentInParent<EntityView>();
        }

        public abstract void RegisterComponents();
    }
}