using _Project._Code.Hero;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.StaticData
{
    public class StaticDataService : IResource
    {
        private PlayerConfig _playerConfig;
        public void Init()
        {
            _playerConfig = Resources.Load<PlayerConfig>("Configs/Player");
        }
        
        public PlayerConfig GetPlayerConfig() => _playerConfig; 
    }
}