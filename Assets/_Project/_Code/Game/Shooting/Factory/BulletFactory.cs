using _Project._Code.Game.Common;
using _Project._Code.Game.Movement;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Shooting.Factory
{
    public class BulletFactory : IResource
    {
        public W.Entity CreateBullet(Vector3 at, Vector3 direction)
        {
            var bulletConfig = W.GetResource<StaticDataService>().GetBulletConfig();
            return W.NewEntity<Default>().Set(
                new WorldPosition { Value = at },
                new Velocity { Value = bulletConfig.MoveSpeed * direction },
                new ViewPrefab { Value = bulletConfig.ViewPrefab },
                new SelfDestructTimer {Value = bulletConfig.LifeTime}
            );
        }
    }
}