using UnityEngine;

namespace Character
{
    public class Status
    {
        public bool Alive { get; private set; } = true; // 角色是否存活
        private int maxHp; // 最大生命值
        private int curHp; // 当前生命值
        public int MaxHp { 
            get => maxHp; 
            set 
            {
                maxHp = value;
                if (CurHp > MaxHp) // 确保当前生命值不超过最大生命值
                {
                    CurHp = MaxHp;
                }
                DeadCheck();
            } 
        }
        public int CurHp { 
            get => curHp; 
            set 
            {
                curHp = value;
                DeadCheck();
            } 
        }
        private readonly CharacterBase character;
        public Status(CharacterBase character)
        {
            maxHp = character.MaxHp; // 设置最大生命值
            curHp = maxHp; // 初始生命值为最大生命值
            this.character = character;
        }
    
        private void DeadCheck()
        {
            if (Alive && CurHp <= 0)
            {
                character.SetDead(); // 如果生命值小于等于0，调用角色死亡方法
                Alive = false; // 设置角色为死亡状态
            }
        }

        public void Hit(int damage)
        {
            damage = Mathf.Max(damage, 0); // 确保伤害值不小于0
            if (Alive)
            {
                CurHp -= damage; // 减少当前生命值
            }
            character.HitEffect();
        }

        public void Respawn()
        {
            Alive = true; // 重置为存活状态
            curHp = MaxHp; // 恢复当前生命值为最大生命值
            character.transform.position = Vector3.zero; // 重置角色位置
            character.gameObject.SetActive(true);
        }
    }
}

