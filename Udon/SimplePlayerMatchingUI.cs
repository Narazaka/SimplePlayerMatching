using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.Udon;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class SimplePlayerMatchingUI : SimplePlayerMatchingEventReceiver
    {
        [SerializeField]
        SimplePlayerMatchingManager _manager;
        [SerializeField]
        RectTransform _canvas;
        [SerializeField]
        Image _image;
        [SerializeField]
        Color _activeColor;
        [SerializeField]
        Color _inactiveColor;
        [SerializeField]
        float scaleFromEyePosition = 1.1f;

        SimplePlayerMatchingState __selfState = null;
        SimplePlayerMatchingState _selfState
        {
            get
            {
                if (__selfState == null)
                {
                    __selfState = _manager._selfState;
                }
                return __selfState;
            }
        }

        public void _OnClick()
        {
            _selfState._ToggleLikedPlayerId((ushort)Networking.GetOwner(gameObject).playerId);
        }

        public override void _OnSimplePlayerMatchingStateUpdated()
        {
            _image.color = _selfState._IsLikedPlayerId((ushort)Networking.GetOwner(gameObject).playerId) ? _activeColor : _inactiveColor;
        }

        void LateUpdate()
        {
            var player = Networking.LocalPlayer;
            var direction = player.GetPosition() - transform.position;
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

            var owner = Networking.GetOwner(gameObject);
            var height = owner.GetAvatarEyeHeightAsMeters() * scaleFromEyePosition;
            _canvas.sizeDelta = new Vector2(_canvas.sizeDelta.x, height / _canvas.localScale.y);
            _canvas.localPosition = Vector3.up * height / 2;
        }

        void OnEnable()
        {
            Logger.Log(Networking.GetOwner(gameObject), "SimplePlayerMatchingUI enabled");
        }
    }
}
