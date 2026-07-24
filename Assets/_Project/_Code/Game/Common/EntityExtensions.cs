using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Common
{
    public static class EntityExtensions
    {
        public static void SetHas<T>(this W.Entity entity, bool has) where T : struct, ITag
        {
            if (has)
                entity.Set<T>();
            else
                entity.Delete<T>();
        }
    }
}