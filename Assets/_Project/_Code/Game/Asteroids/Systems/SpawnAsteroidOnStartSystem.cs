using _Project._Code.Game.Asteroids.Factory;
using _Project._Code.Game.Common;
using _Project._Code.Game.Level.Configs;
using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Asteroids.Systems
{
    public class SpawnAsteroidOnStartSystem : ISystem
    {
        private AsteroidFactory _asteroidFactory;
        private LevelConfig _levelConfig;

        public void Init()
        {
            _asteroidFactory = W.GetResource<AsteroidFactory>();
            _levelConfig = W.GetResource<StaticDataService>().GetLevelConfig();

            for (int i = 0; i < 5; i++)
            {
                float x = RandomUtils.FluctuatePlusMinusOne(Random.Range(-_levelConfig.xHalfSize, _levelConfig.xHalfSize) - 1);
                float y = RandomUtils.FluctuatePlusMinusOne(Random.Range(-_levelConfig.yHalfSize, _levelConfig.yHalfSize) - 1);
                Vector3 spawnPoint = new Vector3(x, y, 0);
                _asteroidFactory.TryCreateAsteroid(spawnPoint, RandomUtils.Range(0f, 360f), 1, out _);
            }
        }
    }
}