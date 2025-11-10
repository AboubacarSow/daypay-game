using PoliceCharacter.FSM;
using System.Collections;
using UnityEngine;

public class SpawnEnemyAI : MonoBehaviour
{
    [SerializeField] EnemyAiStateManager aiManager;
    [SerializeField] GameObject EnemyAI;
    [SerializeField] Transform SpawnPos;
    bool canSpawn=true;
    int _maxEnemyAI = 6;
    int _counter = 0;
    // Update is called once per frame
    void Update()
    {
        if (canSpawn && _counter<_maxEnemyAI && aiManager.isChaseStarted)
        {
            canSpawn = false;
            StartCoroutine(SpawingPros());
        }
    }
    IEnumerator SpawingPros()
    {
        yield return new WaitForSeconds(1.5f);

        Instantiate(EnemyAI, SpawnPos.position, SpawnPos.rotation);
        _counter++;
        yield return new WaitForSeconds(1f);

        Instantiate(EnemyAI, SpawnPos.position, SpawnPos.rotation);
        _counter++;
        yield return new WaitForSeconds(1.5f);

        Instantiate(EnemyAI, SpawnPos.position, SpawnPos.rotation);
        _counter++;
        canSpawn = true;
    }
}
