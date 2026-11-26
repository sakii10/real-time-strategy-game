using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawning : MonoBehaviour
{
    public GameObject AllyPrefab;
    public GameObject EnemyPrefab;
    public Transform AllySummon;
    public Transform EnemySummon;
    private GameController game;
    public int price = 100;

    private void Start()
    {
        game = FindFirstObjectByType<GameController>();
        StartCoroutine(SummonEnemy());
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B) && game.Gold >= price)
        {
                Instantiate(AllyPrefab, AllySummon.position, Quaternion.identity, AllySummon);
                game.Gold -= price;
        }
    }
    IEnumerator SummonEnemy()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3, 8));
            Instantiate(EnemyPrefab, EnemySummon.position, Quaternion.Euler(0, 180, 0), EnemySummon);
        }
    }
}
