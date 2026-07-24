using _Project._Code.Game.View;

namespace _Project._Code.Game.Shooting.Registrars
{
    public class BulletSpawnPointTransformRegistrar : BaseEntityComponentRegistrar
    {
        public override void RegisterComponents()
        {
            Entity.Set(new BulletSpawnPointTransform {Value = transform});
        }
    }
}