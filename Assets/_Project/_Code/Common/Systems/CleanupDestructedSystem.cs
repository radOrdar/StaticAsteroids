using _Project._Code.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code
{
    public class CleanupDestructedSystem : ISystem
    {
        public void Update()
        {
            foreach (var entity in W.Query<All<IsDestructed>>().Entities())
            {
                if (entity.Has<ViewInstance>())
                {
                    Object.Destroy(entity.Ref<ViewInstance>().Value.gameObject);
                    entity.Delete<ViewInstance>();
                }
                entity.Destroy();
            }
        }
    }
}