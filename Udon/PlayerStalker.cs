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
        [SerializeField] bool _useHeadPositionAsEyePosition = true;

        void LateUpdate()
        {
            var player = Networking.GetOwner(gameObject);
            var pos = player.GetPosition();
            _target.transform.position = pos;
            if (_useHeadPositionAsEyePosition)
            {
                var headPos = player.GetBonePosition(HumanBodyBones.Head);
                var height = headPos.y - pos.y;
                _playerAboveHeadTarget.transform.position = headPos + Vector3.up * height * (scaleFromEyePosition - 1f);
            }
            else
            {
                var height = player.GetAvatarEyeHeightAsMeters();
                _playerAboveHeadTarget.transform.position = pos + Vector3.up * height * scaleFromEyePosition;
            }
        }
    }
}
