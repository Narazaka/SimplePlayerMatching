using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace Narazaka.VRChat.SimplePlayerMatching.Internal
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    internal class PlayerStalker : UdonSharpBehaviour
    {
        [SerializeField] Transform _target;
        [SerializeField] Transform _playerAboveHeadTarget;
        [SerializeField] float scaleFromEyePosition = 1.1f;

        void LateUpdate()
        {
            var player = Networking.GetOwner(gameObject);
            var pos = player.GetPosition();
            var height = player.GetAvatarEyeHeightAsMeters();
            _target.transform.position = pos;
            _playerAboveHeadTarget.transform.position = pos + Vector3.up * height * scaleFromEyePosition;
        }
    }
}
