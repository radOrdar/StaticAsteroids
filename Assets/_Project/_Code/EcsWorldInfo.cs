using _Project._Code.Input;
using FFS.Libraries.StaticEcs;

namespace _Project._Code
{
    public struct WT : IWorldType {}
    public abstract class W : World<WT> { }

    public struct GameSystems : ISystemsType { }
    public abstract class GameSys : World<WT>.Systems<GameSystems> { }
    

    public struct InputEntity : IEntityType
    {
        public byte Id() => 1;

        public void OnCreate<TWorld>(World<TWorld>.Entity entity) where TWorld : struct, IWorldType
        {
            entity.Add<RotateInput>();
        }
    }

    public struct PlayerEntity : IEntityType
    {
        public byte Id() => 2;
    }
}