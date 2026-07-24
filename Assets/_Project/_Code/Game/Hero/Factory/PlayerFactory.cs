using _Project._Code.Game.Common;
using _Project._Code.Game.Drag;
using _Project._Code.Game.Hero.Configs;
using _Project._Code.Game.Level;
using _Project._Code.Game.Movement;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Hero.Factory
{
    public class PlayerFactory : IResource
    {
        public W.Entity CreatePlayer(Vector3 at)
        {
            PlayerConfig playerConfig = W.GetResource<StaticDataService>().GetPlayerConfig();
            var playerEntity = W.NewEntity<PlayerEntity>().Set(
                new WorldRotationAngle(),
                new Velocity(),
                new MaxMoveSpeed { Value = playerConfig.MaxSpeed },
                new WorldPosition { Value = at },
                new RotationSpeed { Value = playerConfig.RotationSpeed },
                new ViewPrefab { Value = playerConfig.PlayerPrefab }
            );
            
            playerEntity.Set<IsBoundaryWrap>();
            playerEntity.Set<IsDraggable>();
            
            return playerEntity;
        }
    }
}