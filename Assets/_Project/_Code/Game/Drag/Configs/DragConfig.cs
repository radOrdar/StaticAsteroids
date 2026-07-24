using UnityEngine;

namespace _Project._Code.Game.Drag.Configs
{
    [CreateAssetMenu(fileName = "DragConfig", menuName = "Configs/DragConfig")]
    public class DragConfig : ScriptableObject
    {
        public float DragValue = 0.3f;
    }
}