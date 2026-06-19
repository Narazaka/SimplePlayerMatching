using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using System;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class SimplePlayerMatchingLikeMark : SimplePlayerMatchingEventReceiver
    {
        [SerializeField]
        SimplePlayerMatchingState _state;

        public override void _OnSimplePlayerMatchingStateUpdated()
        {
            gameObject.SetActive(_state._IsLikedPlayerId((ushort)Networking.LocalPlayer.playerId));
        }
    }
}
