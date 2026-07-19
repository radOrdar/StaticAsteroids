using _Project._Code.Asteroids.Configs;
using _Project._Code.Drag.Configs;
using _Project._Code.Hero;
using _Project._Code.Level.Configs;
using _Project._Code.Shooting.Configs;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.StaticData
{
    public class StaticDataService : IResource
    {
        private PlayerConfig _playerConfig;
        private BulletConfig _bulletConfig;
        private AsteroidConfig _asteroidConfig;
        private LevelConfig _levelConfig;
        private DragConfig _dragConfig;

        public void Init()
        {
            _playerConfig = Resources.Load<PlayerConfig>("Configs/PlayerConfig");
            _bulletConfig = Resources.Load<BulletConfig>("Configs/BulletConfig");
            _asteroidConfig = Resources.Load<AsteroidConfig>("Configs/AsteroidConfig");
            _levelConfig = Resources.Load<LevelConfig>("Configs/LevelConfig");
            _dragConfig = Resources.Load<DragConfig>("Configs/DragConfig");
        }
        
        public PlayerConfig GetPlayerConfig() => _playerConfig; 
        public BulletConfig GetBulletConfig() => _bulletConfig;
        public AsteroidConfig GetAsteroidConfig() => _asteroidConfig;
        public LevelConfig GetLevelConfig() => _levelConfig;
        public DragConfig GetDragConfig() => _dragConfig;
    }
}