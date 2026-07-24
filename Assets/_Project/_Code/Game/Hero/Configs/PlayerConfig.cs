using _Project._Code.Game.View;
using UnityEngine;

namespace _Project._Code.Game.Hero.Configs
{
    [CreateAssetMenu(fileName = "Player", menuName = "Configs/Player")]
    public class PlayerConfig : ScriptableObject
    {
        public EntityView PlayerPrefab;
        public float MaxSpeed = 3f;
        public float Acceleration = 1f;
        public float RotationSpeed;
    }
}