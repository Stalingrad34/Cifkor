using UnityEngine;

namespace Coffee.UIExtensions2
{
    public class UIParticleExtAdapter : MonoBehaviour
    {
        [SerializeField] private UIParticleExt _target;

        public float scale
        {
            get => _target.scale; 
            set => _target.scale = value; 
        }
    }
}