using System;
using Character;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : CharacterBase
{
    public static PlayerController Instance { get; private set; }
    public Color PlayerColor = Color.white; // 玩家颜色
    public Shooter shooter;

    public int Exp
    {
        get => exp;
        set
        {
            exp = value;
            GameApp.Instance.CheckLevel();
        }
    }
    private Rigidbody2D rb;
    private bool isDashing = false;
    private Vector2 mousePosition;
    private int exp;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        rb = GetComponent<Rigidbody2D>();
        Init();
        shooter = new Shooter(this);
    }

    private void Update()
    {
        if (GameApp.Instance.State == GameApp.GameState.Break) return;
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        ProcessInput();
    }

    private void ProcessInput()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        bool isDash = Input.GetKey(KeyCode.Space);
        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        if (movement.magnitude > 1)
        {
            movement.Normalize();
        }

        if (isDash && !isDashing && movement != Vector2.zero)
        {
            isDashing = true;
            Debug.Log("Dashing");
            DoDashAnimation();
            rb.linearVelocity = movement * 10f; // 冲刺速度
            Invoke("StopDashing", 0.4f); // 停止冲刺的延时
        }
        else if (!isDashing)
        {
            rb.linearVelocity = movement * 5f;
        }
        
        if (movement != Vector2.zero)
        {
            var mouse = mousePosition - (Vector2)transform.position;
            // 计算旋转角度
            float angle = Mathf.Atan2(mouse.y, mouse.x) * Mathf.Rad2Deg;
            // 设置玩家的旋转
            rb.rotation = angle;
        }
        else if (!isDashing)
        {
            rb.linearVelocity = Vector2.zero; // 停止移动
        }
        
        if (Input.GetMouseButton(0))
        {
            Shoot(); // 射击
        }
    }
    
    private void StopDashing()
    {
        isDashing = false;
    }
    
    private void DoDashAnimation()
    {
        transform.DOScale(new Vector3(1.3f, 0.7f, 1f), 0.1f);
        transform.DOScale(new Vector3(1f, 1f, 1f), 0.15f).SetDelay(0.1f);
    }
    
    private void Shoot()
    {
        // 计算子弹发射方向
        float direction = Mathf.Atan2(mousePosition.y - transform.position.y, mousePosition.x - transform.position.x) * Mathf.Rad2Deg;
        shooter.Shoot(transform.position, direction);
    }

    public override void SetDead()
    {
        gameObject.SetActive(false);
        var deadEffect = Instantiate( Resources.Load<GameObject>("Effects/Prefab/PlayerDead"));
        deadEffect.transform.position = transform.position;
        AudioManager.Instance.PlayEffect("SFX/Dead");
        GameApp.Instance.State = GameApp.GameState.Dead;
        Destroy(deadEffect, 7f);
    }
}
