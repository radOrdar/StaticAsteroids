using _Project._Code.Common;
using _Project._Code.Drag;
using _Project._Code.Level;
using _Project._Code.Movement;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Hero.Factory
{
    public class PlayerFactory : IResource
    {
        public World<WT>.Entity CreatePlayer(Vector3 at)
        {
            PlayerConfig playerConfig = W.GetResource<StaticDataService>().GetPlayerConfig();
            var playerEntity = W.NewEntity<PlayerEntity>().Set(
                new WorldRotationAngle(),
                new MoveDirection(),
                new MoveSpeed(),
                new WorldPosition { Value = at },
                new RotationSpeed { Value = playerConfig.RotationSpeed },
                new ViewPrefab { Value = playerConfig.PlayerPrefab }
            );
            // playerEntity.Set<IsDirectionAlignWithRotation>();
            playerEntity.Set<IsDirectionMovable>();
            playerEntity.Set<IsBoundaryWrap>();
            playerEntity.Set<IsDraggable>();
            
            return playerEntity;
        }
    }
}