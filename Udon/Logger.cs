using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRC.SDKBase;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    public static class Logger
    {
        public static void Log(string message)
        {
            Debug.Log($"[SimplePlayerMatching] {message}");
        }

        public static void Log(ushort playerId, string message)
        {
            var player = VRCPlayerApi.GetPlayerById(playerId);
            var displayName = player != null ? player.displayName : "Unknown";
            Debug.Log($"[SimplePlayerMatching] [{playerId} - {displayName}]: {message}");
        }

        public static void Log(VRCPlayerApi player, string message)
        {
            var playerId = player != null ? player.playerId : -1;
            var displayName = player != null ? player.displayName : "Unknown";
            Debug.Log($"[SimplePlayerMatching] [{playerId} - {displayName}]: {message}");
        }
    }
}
