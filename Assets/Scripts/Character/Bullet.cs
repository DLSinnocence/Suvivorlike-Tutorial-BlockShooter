using System;
using UnityEngine;
using UnityEngine.VFX;

namespace Character
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bullet : MonoBehaviour
    {
        public float Speed = 5f; // 子弹速度
        public float Direction = 0f; // 子弹方向（角度）
        public float LifeTime = 10f; // 子弹生命周期
        public int Damage = 10; // 子弹伤害
        public bool Penetrate; // 穿透
        public string SoundName;
        public GameObject HitEffect;
        private Rigidbody2D rb;
        private float timer = 0f; // 计时器
        private bool alive = true; // 子弹是否存活

        public void Init(Vector2 startPos, float speed, float direction)
        {
            // 初始化子弹
            rb = GetComponent<Rigidbody2D>();
            // 设置子弹的初始位置
            transform.position = startPos;
            Speed = speed;
            Direction = direction;
            // 设置子弹的初始速度和方向
            Vector2 velocity = new Vector2(Mathf.Cos(Direction * Mathf.Deg2Rad), Mathf.Sin(Direction * Mathf.Deg2Rad)) * Speed;
            GetComponent<Rigidbody2D>().linearVelocity = velocity;
            rb.linearVelocity = velocity;
            // 设置子弹的旋转角度
            rb.rotation = Direction;
            AudioManager.Instance.PlayEffect(SoundName);
            GetComponent<VisualEffect>().SetVector4("Color", 7 * PlayerController.Instance.PlayerColor);
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= LifeTime)
            {
                Destroy(gameObject); // 销毁子弹
            }
        }

        // 碰撞
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (alive == false)
            {
                return;
            }
            AudioManager.Instance.PlayEffect("SFX/Hit");
            var hit = Instantiate(HitEffect, transform.position, Quaternion.identity);
            hit.GetComponent<VisualEffect>().SetVector3("Direction", rb.linearVelocity.normalized);
            hit.GetComponent<VisualEffect>().SetVector4("Color", 7 * PlayerController.Instance.PlayerColor);
            Destroy(hit, 2f);
            // 获取被碰撞的对象的层级
            if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                // 处理子弹与敌人碰撞的逻辑
                var enemy = collision.GetComponent<CharacterBase>();
                if (enemy != null && enemy.status.Alive)
                {
                    enemy.status.Hit(Damage);
                }
            }

            if (!Penetrate)
            {
                transform.Find("Head").gameObject.SetActive(false);
                transform.GetComponent<VisualEffect>().SetBool("Enabled", false);
                rb.linearVelocity = Vector2.zero; // 停止子弹移动
                alive = false;
            }
        }
    }
}