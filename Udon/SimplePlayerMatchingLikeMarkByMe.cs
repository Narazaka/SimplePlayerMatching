using System;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class SimplePlayerMatchingLikeMarkByMe : SimplePlayerMatchingEventReceiver
    {
        [SerializeField]
        SimplePlayerMatchingManager _manager;

        SimplePlayerMatchingState _selfState = null;

        public override void _OnSimplePlayerMatchingStateUpdated()
        {
            if (_selfState == null)
            {
                _selfState = _manager._selfState;
            }
            var playerId = (ushort)Networking.GetOwner(gameObject).playerId;
            gameObject.SetActive(_selfState._IsLikedPlayerId(playerId));
        }
    }
}
