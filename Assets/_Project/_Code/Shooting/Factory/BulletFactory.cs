using _Project._Code.Common;
using _Project._Code.Movement;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Shooting.Factory
{
    public class BulletFactory : IResource
    {
        public void CreateBullet(Vector3 at, Vector3 direction)
        {
            var bulletConfig = W.GetResource<StaticDataService>().GetBulletConfig();
            var bulletEntity = W.NewEntity<Default>().Set(
                new WorldPosition { Value = at },
                new MoveDirection { Value = direction },
                new MoveSpeed { Value = bulletConfig.MoveSpeed },
                new ViewPrefab { Value = bulletConfig.ViewPrefab }
            );
            bulletEntity.Set<IsDirectionalMovable>();
        }
    }
}