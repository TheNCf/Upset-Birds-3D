using UnityEngine;

namespace Game.Scripts.Gameplay.PigBase
{
    public class BasePart
    {
        private BasePartView _view;

        private BasePartCollisionHandler _collisionHandler;
        private BasePartDurabilityHandler _durabilityHandler;
        
        public BasePart(BasePartView view)
        {
            _view = view;
            
            _collisionHandler = new BasePartCollisionHandler(view);
            _durabilityHandler = new BasePartDurabilityHandler(view);

            _collisionHandler.Damaged += _durabilityHandler.TakeDamage;
            _durabilityHandler.Destroyed += Destroy;
        }

        private void Destroy()
        {
            _collisionHandler.Damaged -= _durabilityHandler.TakeDamage;
            _durabilityHandler.Destroyed -= Destroy;

            _collisionHandler = null;
            _durabilityHandler = null;
            
            Object.Destroy(_view.gameObject);
        }
    }
}