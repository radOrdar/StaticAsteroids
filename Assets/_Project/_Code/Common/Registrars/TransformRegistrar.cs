using _Project._Code.View;

namespace _Project._Code.Common.Registrars
{
    public class TransformRegistrar : EntityComponentRegistrar
    {
        public override void RegisterComponents()
        {
            Entity.Set(new TransformComponent {Value = transform});
        }
    }
}