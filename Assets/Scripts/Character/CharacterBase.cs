using DG.Tweening;
using UnityEngine;

namespace Character
{
    public abstract class CharacterBase : MonoBehaviour
    {
        public Status status { get; private set; }
        [SerializeField]
        public int MaxHp;
        protected Material material;
        public virtual void Init()
        {
            material = GetComponent<SpriteRenderer>().material; // 获取角色的材质
            status = new Status(this);
        }
    
        public virtual void SetDead()
        {
            if (!status.Alive) return; // 如果角色已经死亡，直接返回
            Destroy(gameObject);
        }
        public void HitEffect()
        {
            material.DOFloat(1f, "_Blend", 0.1f);
            material.DOFloat(0f, "_Blend", 0.1f).SetDelay(0.1f);
        }
    }
}