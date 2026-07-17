using _Project._Code.View;
using UnityEngine;

namespace _Project._Code.Hero
{
    [CreateAssetMenu(fileName = "Player", menuName = "Configs/Player")]
    public class PlayerConfig : ScriptableObject
    {
        public EntityView PlayerPrefab;
        public float MoveSpeed;
        public float RotationSpeed;
    }
}