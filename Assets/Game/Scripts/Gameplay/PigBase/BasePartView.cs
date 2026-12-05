using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.PigBase
{
    public class BasePartView : MonoBehaviour
    {
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }
        [field: SerializeField] public BasePartData BasePartData { get; private set; }

        private BasePart _basePart;
        
        public event Action<Collision> Collided;

        private void Awake()
        {
            _basePart = new BasePart(this);
        }

        private void OnCollisionEnter(Collision collision)
        {
            Collided?.Invoke(collision);
        }
    }
}