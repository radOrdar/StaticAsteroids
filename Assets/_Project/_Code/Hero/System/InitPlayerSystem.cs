using _Project._Code.Hero.Factory;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Hero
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