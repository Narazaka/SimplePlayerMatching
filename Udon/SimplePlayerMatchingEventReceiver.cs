using JetBrains.Annotations;
using UdonSharp;

namespace Narazaka.VRChat.SimplePlayerMatching
{
    public abstract class SimplePlayerMatchingEventReceiver : UdonSharpBehaviour
    {
        [PublicAPI]
        public virtual void _OnSimplePlayerMatchingStateUpdated() { }
    }
}
