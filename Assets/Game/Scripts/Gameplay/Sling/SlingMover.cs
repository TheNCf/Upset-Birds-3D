using Game.Scripts.Gameplay.Interaction;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay.Sling
{
    public class SlingMover : IPickableMover
    {
        private SlingView _slingView;
        private SignalBus _signalBus;
        
        private readonly Vector3 _startPosition;
        private readonly Quaternion _startRotation;

        public SlingMover(SlingView slingView, SignalBus signalBus)
        {
            _slingView = slingView;
            _signalBus = signalBus;
            
            _startPosition = _slingView.transform.position;
            _startRotation = _slingView.transform.rotation;
        }

        public void MoveTo(Transform owner)
        {
            Vector3 targetPosition = owner.transform.position;
            
            if (Vector3.Distance(_startPosition, owner.position) > _slingView.MaxDistance)
                targetPosition = (owner.position - _startPosition).normalized * _slingView.MaxDistance + _startPosition;
            
            _slingView.transform.position = targetPosition;
            _slingView.transform.rotation = Quaternion.LookRotation(targetPosition - _startPosition) 
                                            * Quaternion.Euler(180, -90, 0);
        }
        
        public void Drop()
        {
            Vector3 force = _startPosition - _slingView.transform.position;
            
            _slingView.transform.position = _startPosition;
            _slingView.transform.rotation = _startRotation;
            
            _signalBus.Fire(new BirdLaunchSignal(force));
        }
    }
}