using _Project._Code.Common;
using _Project._Code.Level;
using _Project._Code.Movement;
using _Project._Code.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Asteroids.Factory
{
    public class AsteroidFactory : IResource
    {
        public void CreateAsteroid(Vector3 at, float rotationAngle)
        {
            var asteroidConfig = W.GetResource<StaticDataService>().GetAsteroidConfig();
            
            var asteroidEntity = W.NewEntity<Default>().Set(
                new WorldPosition { Value = at },
                new WorldRotationAngle { Value = rotationAngle },
                new ViewPrefab { Value = asteroidConfig.ViewPrefab },
                new Velocity {Value = Random.onUnitCircle * asteroidConfig.MoveSpeed}
            );

            asteroidEntity.Set<IsAsteroid>();
            asteroidEntity.Set<IsBoundaryWrap>();
        }
    }
}