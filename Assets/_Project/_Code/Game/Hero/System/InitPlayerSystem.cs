using _Project._Code.Game.Hero.Factory;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Hero.System
{
    public class InitPlayerSystem : ISystem
    {
        public void Init()
        {
            var playerFactory = W.GetResource<PlayerFactory>();
            playerFactory.CreatePlayer(Vector3.zero);
        }
    }
}