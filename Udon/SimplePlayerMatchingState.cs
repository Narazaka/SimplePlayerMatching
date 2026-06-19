using JetBrains.Annotations;
using System;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class SimplePlayerMatchingState : UdonSharpBehaviour
    {
        [UdonSynced, FieldChangeCallback(nameof(_likedPlayerIds))]
        ushort[] __likedPlayerIds = new ushort[0];
        ushort[] _likedPlayerIds
        {
            get => __likedPlayerIds;
            set
            {
                __likedPlayerIds = value;
                OnSimplePlayerMatchingStateUpdated();
            }
        }

        [SerializeField]
        SimplePlayerMatchingEventReceiver[] _listeners = new SimplePlayerMatchingEventReceiver[0];
        [SerializeField]
        SimplePlayerMatchingEventReceiver[] _selfListeners = new SimplePlayerMatchingEventReceiver[0];

        public bool _IsLikedPlayerId(ushort playerId)
        {
            return Array.IndexOf(_likedPlayerIds, playerId) >= 0;
        }

        public void _ToggleLikedPlayerId(ushort playerId)
        {
            if (Array.IndexOf(_likedPlayerIds, playerId) >= 0)
            {
                _RemoveLikedPlayerId(playerId);
            }
            else
            {
                _AddLikedPlayerId(playerId);
            }
        }

        public void _AddLikedPlayerId(ushort playerId)
        {
            var len = _likedPlayerIds.Length;
            if (Array.IndexOf(_likedPlayerIds, playerId) >= 0) return;
            var newLikedPlayerIds = new ushort[len + 1];
            Array.Copy(_likedPlayerIds, newLikedPlayerIds, len);
            newLikedPlayerIds[len] = playerId;
            _likedPlayerIds = newLikedPlayerIds;
            RequestSerialization();
        }

        public void _RemoveLikedPlayerId(ushort playerId)
        {
            var len = _likedPlayerIds.Length;
            var index = Array.IndexOf(_likedPlayerIds, playerId);
            if (index < 0) return;
            var newLikedPlayerIds = new ushort[len - 1];
            if (index > 0) Array.Copy(_likedPlayerIds, 0, newLikedPlayerIds, 0, index);
            if (index < len - 1) Array.Copy(_likedPlayerIds, index + 1, newLikedPlayerIds, index, len - index - 1);
            _likedPlayerIds = newLikedPlayerIds;
            RequestSerialization();
        }

        void OnSimplePlayerMatchingStateUpdated()
        {
            foreach (var listener in _listeners)
            {
                listener.SendCustomEvent(nameof(SimplePlayerMatchingEventReceiver._OnSimplePlayerMatchingStateUpdated));
            }
            if (Networking.GetOwner(gameObject).isLocal)
            {
                foreach (var listener in _selfListeners)
                {
                    listener.SendCustomEvent(nameof(SimplePlayerMatchingEventReceiver._OnSimplePlayerMatchingStateUpdated));
                }
            }
        }
    }
}
