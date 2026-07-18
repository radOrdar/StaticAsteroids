using _Project._Code.Common;
using FFS.Libraries.StaticEcs;
using UnityEngine;

namespace _Project._Code.Movement.Systems
{
    public class AlignMoveDirectionWithRotationSystem : ISystem
    {
        public void Update()
        {
            W.Query<All<IsDirectionalMovable, MoveDirection, WorldRotation>>()
                .For(static (ref MoveDirection moveDirection, in WorldRotation rotation) =>
            {
                moveDirection.Value = new Vector3(-Mathf.Sin(Mathf.Deg2Rad * rotation.Value), Mathf.Cos(Mathf.Deg2Rad * rotation.Value), 0);
            });
        }
    }
}