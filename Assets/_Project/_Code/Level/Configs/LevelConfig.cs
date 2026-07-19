using UnityEngine;
using UnityEngine.Serialization;

namespace _Project._Code.Level.Configs
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Configs/LevelConfig", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        public float xHalfSize;
        public float yHalfSize;
    }
}