using FFS.Libraries.StaticEcs;

namespace _Project._Code.Common
{
    public class TimeService : IResource
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;
        public float GameTime => UnityEngine.Time.time;
    }
}