using _Project._Code.Hero;
using _Project._Code.Shooting.Configs;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.StaticData
{
    public class StaticDataService : IResource
    {
        private PlayerConfig _playerConfig;
        private BulletConfig _bulletConfig;

        public void Init()
        {
            _playerConfig = Resources.Load<PlayerConfig>("Configs/Player");
            _bulletConfig = Resources.Load<BulletConfig>("Configs/BulletConfig");
        }
        
        public PlayerConfig GetPlayerConfig() => _playerConfig; 
        public BulletConfig GetBulletConfig() => _bulletConfig;
    }
}