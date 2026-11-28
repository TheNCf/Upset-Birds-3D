using UnityEngine;

namespace Game.Scripts.Gameplay.Sling
{
    public class BirdLaunchSignal
    {
        public BirdLaunchSignal(Vector3 force)
        {
            Force = force;
        }

        public Vector3 Force { get; }
    }
}