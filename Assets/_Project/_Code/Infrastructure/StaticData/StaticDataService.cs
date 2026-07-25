using System.Linq;
using _Project._Code.Game.Asteroids.Configs;
using _Project._Code.Game.Drag.Configs;
using _Project._Code.Game.Hero.Configs;
using _Project._Code.Game.Level.Configs;
using _Project._Code.Game.Shooting.Configs;
using _Project._Code.Game.VFX.Configs;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Infrastructure.StaticData
{
    public class StaticDataService : IResource
    {
        private PlayerConfig _playerConfig;
        private BulletConfig _bulletConfig;
        private AsteroidConfig[] _asteroidConfigs;
        private LevelConfig _levelConfig;
        private DragConfig _dragConfig;
        private VFXConfig _vfxConfig;

        public void Init()
        {
            _playerConfig = Resources.Load<PlayerConfig>("Configs/PlayerConfig");
            _bulletConfig = Resources.Load<BulletConfig>("Configs/BulletConfig");
            _asteroidConfigs = Resources.LoadAll<AsteroidConfig>("Configs/Asteroid");
            _levelConfig = Resources.Load<LevelConfig>("Configs/LevelConfig");
            _dragConfig = Resources.Load<DragConfig>("Configs/DragConfig");
            _vfxConfig = Resources.Load<VFXConfig>("Configs/VFXConfig");
        }
        
        public PlayerConfig GetPlayerConfig() => _playerConfig; 
        public BulletConfig GetBulletConfig() => _bulletConfig;
        
        public bool TryGetAsteroidConfig(int level, out AsteroidConfig config)
        {
            config = _asteroidConfigs.FirstOrDefault(c => c.Level == level);
            return config is not null;
        }

        public LevelConfig GetLevelConfig() => _levelConfig;
        public DragConfig GetDragConfig() => _dragConfig;
        public VFXConfig GetVFXConfig() => _vfxConfig;
    }
}