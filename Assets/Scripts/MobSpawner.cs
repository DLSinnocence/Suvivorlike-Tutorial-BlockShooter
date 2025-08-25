using Character;
using UnityEngine;

public class MobSpawner : MonoBehaviour
{
    public static MobSpawner Instance { get; private set; }
    public Vector2 SpawnAreaSize = new Vector2(5f, 5f); // 生成区域的大小
    public GameObject MobPrefab; // 怪物预制体
    public int MobCount = 5; // 生成的怪物数量
    public float SpawnInterval = 2f; // 怪物生成间隔时间
    public int MobHealth = 100; // 怪物的初始生命值
    private float spawnTimer = 0f; // 计时器
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // 初始化计时器
        spawnTimer = SpawnInterval;
    }

    private void Update()
    {
        if (GameApp.Instance.State == GameApp.GameState.Break || GameApp.Instance.State == GameApp.GameState.Dead) return;
        // 更新计时器
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnMobs();
            spawnTimer = SpawnInterval; // 重置计时器
        }
    }

    private void SpawnMobs()
    {
        for (int i = 0; i < MobCount; i++)
        {
            Vector2 spawnPosition = new Vector2(
                Random.Range(-SpawnAreaSize.x / 2, SpawnAreaSize.x / 2),
                Random.Range(-SpawnAreaSize.y / 2, SpawnAreaSize.y / 2)
            );
            var obj = Instantiate(MobPrefab, spawnPosition, Quaternion.identity);
            var enemy = obj.AddComponent<Enemy>();
            enemy.MaxHp = 100;
            enemy.Init();
        }
    }
}