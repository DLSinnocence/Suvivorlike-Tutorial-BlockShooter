using Character;
using UnityEngine;
using UnityEngine.VFX;
using System;
using System.Collections;
using System.Collections.Generic;
namespace Character
{
    public class Enemy : CharacterBase
    {
        private void Update()
        {
            if (GameApp.Instance.State == GameApp.GameState.Break) return;
            // 这里可以添加敌人的行为逻辑
            if (status.Alive)
            {
                MoveToPlayer();
            }
        }
        
        private void MoveToPlayer()
        {
            if (PlayerController.Instance != null)
            {
                Vector2 direction = (PlayerController.Instance.transform.position - transform.position).normalized;
                float speed = 2f; // 敌人的移动速度
                transform.position += (Vector3)direction * speed * Time.deltaTime;

                // 计算旋转角度
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            }
        }

        public override void SetDead()
        {
            base.SetDead();
            var deadEffect = Instantiate( Resources.Load<GameObject>("Effects/Prefab/EffectDead"));
            deadEffect.transform.position = transform.position;
            AudioManager.Instance.PlayEffect("SFX/Dead");
            PlayerController.Instance.Exp += 1;
            Destroy(deadEffect, 7f);
        }

        public void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                // 处理敌人与玩家碰撞的逻辑
                var player = other.gameObject?.GetComponent<PlayerController>();
                if (player != null && player.status.Alive)
                {
                    player.status.Hit(10); // 假设敌人造成10点伤害
                    Debug.Log($"{player.gameObject.name} hit by enemy!");
                }
                SetDead();
            }
        }
    }
}