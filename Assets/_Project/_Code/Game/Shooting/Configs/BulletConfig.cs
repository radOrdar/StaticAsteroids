using _Project._Code.Game.View;
using UnityEngine;

namespace _Project._Code.Game.Shooting.Configs
{
    [CreateAssetMenu(fileName = "BulletConfig", menuName = "Configs/Bullet")]
    public class BulletConfig : ScriptableObject
    {
        public EntityView ViewPrefab;
        public float MoveSpeed;
        public float LifeTime;
    }
}