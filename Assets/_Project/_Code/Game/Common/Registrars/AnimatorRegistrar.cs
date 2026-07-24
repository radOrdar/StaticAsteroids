using _Project._Code.Game.View;
using UnityEngine;

namespace _Project._Code.Game.Common.Registrars
{
    public class AnimatorRegistrar : BaseEntityComponentRegistrar
    {
        public override void RegisterComponents()
        {
            Entity.Set(new AnimatorComponent { Value = GetComponent<Animator>() });
        }
    }
}