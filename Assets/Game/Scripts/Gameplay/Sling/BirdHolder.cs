using Game.Scripts.Gameplay.Birds;
using Game.Scripts.Gameplay.Interaction;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay.Sling
{
    public class BirdHolder
    {
        private SlingView _slingView;
        private SignalBus _signalBus;

        private BirdMover _holdedBird;
        private BirdMover _lastBird;

        public BirdHolder(SlingView slingView, SignalBus signalBus)
        {
            _slingView = slingView;
            _signalBus = signalBus;

            _slingView.ColliderTriggered += OnColliderTriggered;
            _signalBus.Subscribe<BirdLaunchSignal>(LaunchBird);
        }

        private void OnColliderTriggered(Collider other)
        {
            if (other.TryGetComponent(out BirdView bird))
            {
                if (bird.Mover == _lastBird)
                {
                    _lastBird = null;
                    return;
                }
                
                _lastBird = _holdedBird;
                _holdedBird?.Drop();
                _holdedBird = bird.Mover as BirdMover;
                _holdedBird?.MoveTo(_slingView.BirdPlace);
            }
        }

        private void LaunchBird(BirdLaunchSignal signal)
        {
            _holdedBird?.Drop();
            _lastBird = _holdedBird;
            _holdedBird?.Launch(signal.Force);
        }
    }
}