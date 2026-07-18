using _Project._Code.Common;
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
                new WorldRotation(),
                new MoveDirection(),
                new WorldPosition { Value = at },
                new MoveSpeed { Value = playerConfig.MoveSpeed },
                new RotationSpeed { Value = playerConfig.RotationSpeed },
                new ViewPrefab { Value = playerConfig.PlayerPrefab }
            );
            
            return playerEntity;
        }
    }
}