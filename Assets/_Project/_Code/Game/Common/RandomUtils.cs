using UnityEngine;

namespace _Project._Code.Game.Common
{
    public static class RandomUtils
    {
        public static float RandomSign => Mathf.Sign(Random.Range(-1f, 1f));
        public static float FluctuatePlusMinusOne(float value) => value + Random.Range(0f, 1f) * RandomSign;
        public static float Range(float minInclusive, float maxInclusive) => Random.Range(minInclusive, maxInclusive);
    }
}