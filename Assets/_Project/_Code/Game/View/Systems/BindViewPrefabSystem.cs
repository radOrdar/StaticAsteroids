using _Project._Code.Game.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.View.Systems
{
    public class BindViewPrefabSystem : ISystem
    {
        public void Update()
        {
            foreach (World<WT>.Entity entity in W.Query<All<ViewPrefab>, None<ViewInstance>>().Entities())
            {
                EntityView entityView = Object.Instantiate(entity.Read<ViewPrefab>().Value);
                entityView.SetEntity(entity);
            }
        }
    }
}