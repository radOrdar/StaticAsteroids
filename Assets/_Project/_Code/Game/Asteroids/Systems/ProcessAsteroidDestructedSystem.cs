using _Project._Code.Game.Asteroids.Factory;
using _Project._Code.Game.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Asteroids.Systems
{
    public class ProcessAsteroidDestructedSystem : ISystem
    {
        private AsteroidFactory _asteroidFactory;
        private VFXFactory _vfxFactory;

        public void Init()
        {
            _asteroidFactory = W.GetResource<AsteroidFactory>();
            _vfxFactory = W.GetResource<VFXFactory>();
        }

        public void Update()
        {
            foreach (var entity in W.Query<All<Asteroid, IsDestructed>>().Entities())
            {
                _vfxFactory.CreateAsteroidDeathVFX(entity.Read<WorldPosition>().Value);
                //если уровень астероида меньше максимального заспавнить два новых следующего уровня

                int currentLevel = entity.Read<Asteroid>().Level;
                var currentPos = entity.Read<WorldPosition>().Value;
                for (int i = 2; i > 0; i--)
                    _asteroidFactory.TryCreateAsteroid(currentPos + (Vector3)Random.onUnitCircle * 0.2f, RandomUtils.Range(0f, 360f), currentLevel + 1, out _);
            }
        }
    }
}