using System;

namespace Game.Scripts.Gameplay.PigBase
{
    public class BasePartDurabilityHandler
    {
        private BasePartView _view;

        private float _durability;

        public event Action Destroyed;

        public BasePartDurabilityHandler(BasePartView view)
        {
            _view = view;
            
            _durability = _view.BasePartData.Durability;
        }

        public void TakeDamage(float damage)
        {
            _durability -= damage;

            if (_durability <= 0)
                Destroyed?.Invoke();
        }
    }
}