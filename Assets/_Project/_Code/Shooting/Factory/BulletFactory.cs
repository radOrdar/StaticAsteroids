using _Project._Code.Common;
using _Project._Code.Movement;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Shooting.Factory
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