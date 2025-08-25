using UnityEngine;

namespace Character
{
    public class Shooter
    {
        public float ShootCD { get; set; } = 0.1f; // 射击冷却时间（秒）
        public int BulletSpeed { get; set; } = 10; // 子弹速度
        public int BulletDamage { get; set; } = 10; // 子弹伤害
        public int ShootCount { get; set; } = 1; // 每次射击的子弹数量
        public float OffsetAngle { get; set; } = 5f; // 射击偏移量
        private float lastShootTime = 0f; // 上次射击时间
        private CharacterBase character; // 角色引用

        public Shooter(CharacterBase character)
        {
            this.character = character;
        }

        public void Shoot(Vector2 startPos, float direction)
        {
            if (Time.time - lastShootTime >= ShootCD)
            {
                lastShootTime = Time.time; // 更新上次射击时间

                for (int i = 0; i < ShootCount; i++)
                {
                    // 加上随机偏移(正负)
                    float offset = Random.Range(-OffsetAngle, OffsetAngle);
                    // 计算射击方向
                    float shootDirection = direction + offset;
                    FireBullet(startPos, shootDirection);
                }
            }
        }

        private void FireBullet(Vector2 startPos, float direction)
        {
            // 实现射击逻辑
            var bullet = Object.Instantiate(Resources.Load<GameObject>("Model/Bullets/TrailBullet"));
            bullet.transform.GetComponent<Bullet>().Init(startPos, 15f, direction);

            // 添加碰撞检测和伤害逻辑
            Bullet bulletComponent = bullet.GetComponent<Bullet>();
            bulletComponent.Damage = BulletDamage;
            bulletComponent.Speed = BulletSpeed;
        }
    }
}