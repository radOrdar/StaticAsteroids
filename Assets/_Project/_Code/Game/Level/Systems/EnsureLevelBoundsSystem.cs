using _Project._Code.Game.Common;
using _Project._Code.Game.Level.Configs;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Level.Systems
{
    public class EnsureLevelBoundsSystem : ISystem
    {
        public void Update()
        {
            var levelConfig = W.GetResource<StaticDataService>().GetLevelConfig();

            foreach (var entity in W.Query<All<IsBoundaryWrap>>().Entities())
            {
                ref var worldPosition = ref entity.Mut<WorldPosition>();
                EnsureLevelBounds(ref worldPosition, levelConfig);
            } 
        }

        private void EnsureLevelBounds(ref WorldPosition worldPosition, LevelConfig levelConfig)
        {
            if (worldPosition.Value.x < -levelConfig.xHalfSize || worldPosition.Value.x > levelConfig.xHalfSize)
            {
                worldPosition.Value.x = -Mathf.Sign(worldPosition.Value.x) * levelConfig.xHalfSize;
                float deltaY = levelConfig.yHalfSize - worldPosition.Value.y;
                worldPosition.Value.y = -levelConfig.yHalfSize + deltaY;
            }

            if (worldPosition.Value.y < -levelConfig.yHalfSize ||  worldPosition.Value.y > levelConfig.yHalfSize)
            {
                worldPosition.Value.y = -Mathf.Sign(worldPosition.Value.y) * levelConfig.yHalfSize;
                float deltaX = levelConfig.xHalfSize - worldPosition.Value.x;
                worldPosition.Value.x = -levelConfig.xHalfSize + deltaX;
            }
        }
    }
    
}