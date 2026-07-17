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
            var playerEntity = W.NewEntity<PlayerEntity>();
            playerEntity.Set(new WorldPosition {Value = at});
            playerEntity.Add<WorldRotation>();
            playerEntity.Add<MoveDirection>();
            playerEntity.Set(new MoveSpeed {Value = playerConfig.MoveSpeed});
            playerEntity.Set(new RotationSpeed {Value = playerConfig.RotationSpeed});
            playerEntity.Set(new ViewPrefab { Value = playerConfig.PlayerPrefab });

            return playerEntity;
        }
    }
}