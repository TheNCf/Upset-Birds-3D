using UnityEngine;

namespace Game.Scripts.Gameplay.PigBase
{
    [CreateAssetMenu(fileName = "New Base Part Data", menuName = "Game/Base Part Data", order = 0)]
    public class BasePartData : ScriptableObject
    {
        [field: SerializeField] public float Durability { get; private set; } = 100;
    }
}