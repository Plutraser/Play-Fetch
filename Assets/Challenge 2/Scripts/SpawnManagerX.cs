using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] ballPrefabs;

    private float spawnLimitXLeft = -22;
    private float spawnLimitXRight = 7;
    private float spawnPosY = 30;

    private float startDelay = 1.0f;
    private float spawnInterval;


    // Start is called before the first frame update
    void Start()
    {
        spawnInterval = Random.Range(3, 5f); //Making the spawn interval 3 to 5 seconds (Initializing here to avoid error)
        InvokeRepeating("SpawnRandomBall", startDelay, spawnInterval);
    }

    // Spawn random ball at random x position at top of play area
    void SpawnRandomBall ()
    {
        int randomization = Random.Range(0, ballPrefabs.Length); // Randomizes which ball is spawned
        // Generate random ball index and random spawn position
        Vector3 spawnPos = new Vector3(Random.Range(spawnLimitXLeft, spawnLimitXRight), spawnPosY, 0);

        // instantiate ball at random spawn location
        Instantiate(ballPrefabs[randomization], spawnPos, ballPrefabs[randomization].transform.rotation);
    }

}
