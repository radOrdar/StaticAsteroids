using _Project._Code.View;

namespace _Project._Code.Shooting.Registrars
{
    public class BulletSpawnPointTransformRegistrar : EntityComponentRegistrar
    {
        public override void RegisterComponents()
        {
            Entity.Set(new BulletSpawnPointTransform {Value = transform});
        }
    }
}