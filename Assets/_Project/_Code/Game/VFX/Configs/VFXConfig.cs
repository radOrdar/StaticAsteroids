using UnityEngine;

namespace _Project._Code.Game.VFX.Configs
{
    [CreateAssetMenu(fileName = "VFXConfig", menuName = "Configs/VFXConfig", order = 0)]
    public class VFXConfig : ScriptableObject
    {
        public ParticleSystem AsteroidDeathVFXPrefab;
    }
}