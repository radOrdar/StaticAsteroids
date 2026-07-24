using _Project._Code.Game.Common;
using _Project._Code.Game.Input;
using _Project._Code.Game.Shooting.Factory;
using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Shooting.Systems
{
    public class SpawnBulletSystem : ISystem
    {
        private BulletFactory _bulletFactory;

        public void Init()
        {
            _bulletFactory = W.GetResource<BulletFactory>();
        }

        public void Update()
        {
            W.Query<EntityIs<InputEntity>>().One(out var inputEntity);
            if (!inputEntity.Has<IsShootInput>())
            {
                return;
            }

            foreach (var entity in W.Query<All<TransformComponent, BulletSpawnPointTransform>>().Entities())
            {
                var spawnPosition = entity.Read<BulletSpawnPointTransform>().Value.position;
                var heroPosition = entity.Read<TransformComponent>().Value.position;
                var bulletDirection = (spawnPosition - heroPosition).normalized;
                _bulletFactory.CreateBullet(spawnPosition, bulletDirection);
            }
        }
    }
}