using FFS.Libraries.StaticEcs;

namespace _Project._Code.Game.Common
{
    public static class EntityExtensions
    {
        public static void SetTag<T>(this W.Entity entity, bool exists) where T : struct, ITag
        {
            if (exists)
                entity.Set<T>();
            else
                entity.Delete<T>();
        }
    }
}