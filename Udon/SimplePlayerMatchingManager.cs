using System;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class SimplePlayerMatchingManager : SimplePlayerMatchingEventReceiver
    {
        [SerializeField]
        SimplePlayerMatchingUIManager _uiManager;
        [SerializeField]
        SimplePlayerMatchingState _stateTemplate;
        [SerializeField]
        SimplePlayerMatchingLikeMarkByMe _byMeTemplate;

        SimplePlayerMatchingState __selfState;
        public SimplePlayerMatchingState _selfState
        {
            get
            {
                if (__selfState == null)
                {
                    __selfState = (SimplePlayerMatchingState)Networking.FindComponentInPlayerObjects(Networking.LocalPlayer, _stateTemplate);
                }
                return __selfState;
            }
        }

        SimplePlayerMatchingLikeMarkByMe[] _byMes = new SimplePlayerMatchingLikeMarkByMe[0];
        public override void OnPlayerJoined(VRCPlayerApi player)
        {
            var byMe = (SimplePlayerMatchingLikeMarkByMe)Networking.FindComponentInPlayerObjects(player, _byMeTemplate);
            var newByMes = new SimplePlayerMatchingLikeMarkByMe[_byMes.Length + 1];
            Array.Copy(_byMes, newByMes, _byMes.Length);
            newByMes[newByMes.Length - 1] = byMe;
            _byMes = newByMes;
        }

        public override void OnPlayerLeft(VRCPlayerApi player)
        {
            var newByMes = new SimplePlayerMatchingLikeMarkByMe[_byMes.Length - 1];
            var byMe = (SimplePlayerMatchingLikeMarkByMe)Networking.FindComponentInPlayerObjects(player, _byMeTemplate);
            var index = Array.IndexOf(_byMes, byMe);
            if (index != -1)
            {
                Array.Copy(_byMes, 0, newByMes, 0, index);
                Array.Copy(_byMes, index + 1, newByMes, index, _byMes.Length - index - 1);
                _byMes = newByMes;
            }
        }

        public override void _OnSimplePlayerMatchingStateUpdated()
        {
            _uiManager._OnSimplePlayerMatchingStateUpdated();

            var hasInvalid = false;
            foreach (var byMe in _byMes)
            {
                if (Utilities.IsValid(byMe))
                {
                    byMe._OnSimplePlayerMatchingStateUpdated();
                }
                else
                {
                    hasInvalid = true;
                }
            }

            if (hasInvalid)
            {
                CleanInvalids();
            }
        }

        void CleanInvalids()
        {
            var newByMes = new SimplePlayerMatchingLikeMarkByMe[_byMes.Length];
            var count = 0;
            foreach (var byMe in _byMes)
            {
                if (Utilities.IsValid(byMe))
                {
                    newByMes[count++] = byMe;
                }
            }
            var resizedByMes = new SimplePlayerMatchingLikeMarkByMe[count];
            Array.Copy(newByMes, resizedByMes, count);
            _byMes = resizedByMes;
        }
    }
}
