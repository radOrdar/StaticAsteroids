using _Project._Code.Common;
using _Project._Code.View;
using UnityEngine;

namespace _Project._Code.Asteroids.Configs
{
    [CreateAssetMenu(fileName = "AsteroidConfig", menuName = "Configs/AsteroidConfig", order = 0)]
    public class AsteroidConfig : ScriptableObject
    {
        public int Level;
        public EntityView ViewPrefab;
        public FloatRange MoveSpeedRange;
    }
}