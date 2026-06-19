using System;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using VRC.Udon.Common;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class SimplePlayerMatchingUIManager : SimplePlayerMatchingEventReceiver
    {
        [SerializeField]
        SimplePlayerMatchingUI _uiTemplate;
        [SerializeField]
        float _selectModeThreshold = 0.5f;

        bool _isVr;

        bool __selectMode;
        bool _selectMode
        {
            get => __selectMode;
            set
            {
                if (__selectMode != value)
                {
                    Logger.Log($"Select mode changed to {value}");
                    __selectMode = value;
                    OnSelectModeChanged();
                }
            }
        }

        SimplePlayerMatchingUI[] _uis = new SimplePlayerMatchingUI[0];

        public override void OnPlayerJoined(VRCPlayerApi player)
        {
            if (player.isLocal) return;

            var ui = (SimplePlayerMatchingUI)Networking.FindComponentInPlayerObjects(player, _uiTemplate);
            var newUis = new SimplePlayerMatchingUI[_uis.Length + 1];
            Array.Copy(_uis, newUis, _uis.Length);
            newUis[newUis.Length - 1] = ui;
            _uis = newUis;

            if (_selectMode)
            {
                ui.gameObject.SetActive(true);
            }
        }

        public override void OnPlayerLeft(VRCPlayerApi player)
        {
            var newUis = new SimplePlayerMatchingUI[_uis.Length - 1];
            var ui = (SimplePlayerMatchingUI)Networking.FindComponentInPlayerObjects(player, _uiTemplate);
            var index = Array.IndexOf(_uis, ui);
            if (index != -1)
            {
                Array.Copy(_uis, 0, newUis, 0, index);
                Array.Copy(_uis, index + 1, newUis, index, _uis.Length - index - 1);
                _uis = newUis;
            }
        }

        void Start()
        {
            _isVr = Networking.LocalPlayer.IsUserInVR();
        }

        void Update()
        {
            if (!_isVr) DetectInputDesktop();
        }

        public override void InputLookVertical(float value, UdonInputEventArgs args)
        {
            if (_isVr) _selectMode = value >= _selectModeThreshold;
        }

        void DetectInputDesktop()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                _selectMode = true;
            }
            else if (Input.GetKeyUp(KeyCode.Tab))
            {
                _selectMode = false;
            }
        }

        void OnSelectModeChanged()
        {
            var hasInvalid = false;
            foreach (var ui in _uis)
            {
                if (Utilities.IsValid(ui))
                {
                    ui.gameObject.SetActive(_selectMode);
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

        public override void _OnSimplePlayerMatchingStateUpdated()
        {
            var hasInvalid = false;
            foreach (var ui in _uis)
            {
                if (Utilities.IsValid(ui))
                {
                    ui._OnSimplePlayerMatchingStateUpdated();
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
            var newUis = new SimplePlayerMatchingUI[_uis.Length];
            var count = 0;
            foreach (var ui in _uis)
            {
                if (Utilities.IsValid(ui))
                {
                    newUis[count++] = ui;
                }
            }
            var resizedUis = new SimplePlayerMatchingUI[count];
            Array.Copy(newUis, resizedUis, count);
            _uis = resizedUis;
        }
    }
}
