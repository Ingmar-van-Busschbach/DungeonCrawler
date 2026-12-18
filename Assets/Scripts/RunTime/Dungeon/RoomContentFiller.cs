using Inventory;
using System.Collections.Generic;
using UnityEngine;

public class RoomContentFiller : ProceduralGenerator
{
    private DungeonWrapper dungeonWrapper;
    private PlayerSpawner spawner;
    [Range(0, 100)][SerializeField] private int seed = 90;
    [Range(0, 100)][SerializeField] private int lootChancePercent = 25;
    [Range(0, 3)][SerializeField] private int roomMinFillAmount;
    [Range(0, 10)][SerializeField] private int roomMaxFillAmount;
    [Range(0, 10)][SerializeField] private float radius = 4;
    [Range(0, 1)][SerializeField] private float secondEnemyChance = 0.2f;


    [SerializeField] private GameObject lootPrefab;
    [SerializeField] private EnemyGridMovement enemyPrefab;
    [SerializeField] private EnemyGridMovement enemyPrefab2;
    [SerializeField] private BossController bossPrefab;
    [SerializeField] private Transform visualizerParent;

    private System.Random numberGenerator;

    private void OnEnable()
    {
        dungeonWrapper = GetComponent<DungeonWrapper>();
        spawner = GetComponent<PlayerSpawner>();
        dungeonWrapper.onSpawnRoomSelector += FillRoomsWithContent;
    }

    private void OnDisable()
    {
        dungeonWrapper.onSpawnRoomSelector -= FillRoomsWithContent;
    }

    private void FillRoomsWithContent()
    {
        numberGenerator = new System.Random(seed);
        for (int i = 0; i < dungeonWrapper.reducedRooms.Count; i++)
        {
            if (i == dungeonWrapper.playerSpawnRoomIndex)
            {
                continue;
            }
            if (i == dungeonWrapper.bossSpawnRoomIndex)
            {
                Vector2 position2D = dungeonWrapper.reducedRooms[i].room.center;
                position2D = new Vector2(Mathf.Round(position2D.x), Mathf.Round(position2D.y));
                BossController enemy = Instantiate(bossPrefab, new Vector3(position2D.x, 0, position2D.y), Quaternion.identity);
                enemy.playerSpawner = spawner;
                SingletonEnemyTurnManager.Instance.enemyTurnManager.enemies.Add(enemy);
                enemy.name = "Boss";
                spawner.onPlayerSpawned += enemy.OnPlayerSpawned;
                BossAttackVisualizer visualizer = enemy.gameObject.GetComponent<BossAttackVisualizer>();
                visualizer.parent = visualizerParent;
                continue;
            }
            List<Vector2> points = PoissonDiscSampling.GeneratePoints(radius, dungeonWrapper.reducedRooms[i].room.size - new Vector2(2 * radius, 2 * radius), seed, 20);
            int randomFillAmount = numberGenerator.Next(Mathf.Min(roomMinFillAmount, points.Count), Mathf.Min(roomMaxFillAmount, points.Count));
            Vector2 position = dungeonWrapper.reducedRooms[i].room.position;
            Vector3 roomLocation = new Vector3(position.x + radius, 0, position.y + radius);
            for (int j = 0; j < randomFillAmount; j++)
            {
                int randomLootChance = numberGenerator.Next(0, 100);
                if (randomLootChance <= lootChancePercent)
                {
                    GameObject loot = Instantiate(lootPrefab, new Vector3(points[j].x, 0, points[j].y) + roomLocation, Quaternion.identity);
                    ItemGiver itemGiver = loot.GetComponentInChildren<ItemGiver>();
                    itemGiver.random = new System.Random(numberGenerator.Next());
                }
                else
                {
                    EnemyGridMovement enemy;
                    if ((float)j / (float) randomFillAmount > 1 - secondEnemyChance)
                    {
                        enemy = Instantiate(enemyPrefab2, new Vector3(points[j].x, 0, points[j].y) + roomLocation, Quaternion.identity);
                    }
                    else
                    {
                        enemy = Instantiate(enemyPrefab, new Vector3(points[j].x, 0, points[j].y) + roomLocation, Quaternion.identity);
                    }
                    enemy.playerSpawner = spawner;
                    SingletonEnemyTurnManager.Instance.enemyTurnManager.enemies.Add(enemy);
                    enemy.name = "Enemy " + SingletonEnemyTurnManager.Instance.enemyTurnManager.enemies.Count;
                    spawner.onPlayerSpawned += enemy.OnPlayerSpawned;
                }
            }
        }
        StartCoroutine(dungeonWrapper.ChangeDungeonStatus(DungeonWrapper.DungeonStatus.RoomsFilledWithContent));
    }
}
