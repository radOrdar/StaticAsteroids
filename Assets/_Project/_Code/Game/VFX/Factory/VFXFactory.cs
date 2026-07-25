using _Project._Code.Infrastructure.StaticData;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Game.Asteroids.Systems
{
    public class VFXFactory : IResource
    {
        public void CreateAsteroidDeathVFX(Vector3 at)
        {
            var vfxPf = W.GetResource<StaticDataService>().GetVFXConfig().AsteroidDeathVFXPrefab;
            Object.Instantiate(vfxPf, at, Quaternion.identity);
        }
    }
}