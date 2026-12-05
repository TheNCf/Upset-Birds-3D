using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.PigBase
{
    public class BasePartCollisionHandler
    {
        private BasePartView _view;

        private float _durability;

        public event Action<float> Damaged;

        public BasePartCollisionHandler(BasePartView view)
        {
            _view = view;

            _view.Collided += OnCollision;
        }

        private void OnCollision(Collision collision)
        {
            float mass = collision.rigidbody == null ? 1 : collision.rigidbody.mass;
            float damage = collision.relativeVelocity.magnitude * mass;
            
            if (damage < 1)
                return;
            
            Damaged?.Invoke(damage);
        }
    }
}