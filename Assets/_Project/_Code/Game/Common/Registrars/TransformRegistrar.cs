using _Project._Code.Game.View;

namespace _Project._Code.Game.Common.Registrars
{
    public class TransformRegistrar : BaseEntityComponentRegistrar
    {
        public override void RegisterComponents()
        {
            Entity.Set(new TransformComponent {Value = transform});
        }
    }
}