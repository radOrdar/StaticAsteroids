using FFS.Libraries.StaticEcs;

namespace _Project._Code.Common
{
    public static class EntityExtensions
    {
        public static void SetHas<T>(this World<WT>.Entity entity, bool has) where T : struct, ITag
        {
            if (has)
                entity.Set<T>();
            else
                entity.Delete<T>();
        }
    }
}