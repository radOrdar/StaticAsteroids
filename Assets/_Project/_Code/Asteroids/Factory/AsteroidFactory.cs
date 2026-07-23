using _Project._Code.Asteroids.Configs;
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
        public bool TryCreateAsteroid(Vector3 at, float rotationAngle, int level, out W.Entity asteroidEntity)
        {
            if (!W.GetResource<StaticDataService>().TryGetAsteroidConfig(level, out AsteroidConfig asteroidConfig))
            {
                asteroidEntity = default;
                return false;
            }
            
            asteroidEntity = W.NewEntity<Default>().Set(
                new WorldPosition { Value = at },
                new WorldRotationAngle { Value = rotationAngle },
                new ViewPrefab { Value = asteroidConfig.ViewPrefab },
                new Velocity { Value = Random.onUnitCircle * RandomUtils.Range(asteroidConfig.MoveSpeedRange.Min, asteroidConfig.MoveSpeedRange.Max) }
            );

            asteroidEntity.Set(new Asteroid { Level = level });
            asteroidEntity.Set<IsBoundaryWrap>();
                
            return true;
        }
    }
}