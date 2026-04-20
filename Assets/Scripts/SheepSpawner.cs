using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SheepSpawner : MonoBehaviour
{
    public bool canSpawn = true; // 1
    public GameObject sheepPrefab; // 2
    public List<Transform> sheepSpawnPositions = new List<Transform>(); // 3
    public float timeBetweenSpawns;
    private List<GameObject> sheepList = new List<GameObject>(); // 5

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SpawnSheep()
    {
        Vector3 randomPosition = sheepSpawnPositions[Random.Range(0,
       sheepSpawnPositions.Count)].position; 
        GameObject sheep = Instantiate(sheepPrefab, randomPosition,
       sheepPrefab.transform.rotation);

        int randomRoll = Random.Range(0, 100);
        string sheepType = "";

        if (randomRoll < 10)
        {
            sheepType = "Powerup";
        }
        else if (randomRoll < 30)
        {
            sheepType = "Fast";
        }
        else
        {
            sheepType = "Normal";
        }

        sheep.GetComponent<Sheep>().SetSheepType(sheepType);
        sheepList.Add(sheep); 

        sheep.GetComponent<Sheep>().SetSpawner(this); 
    }
    private IEnumerator SpawnRoutine()
    {
        while (canSpawn) 
        {
            SpawnSheep(); 
            yield return new WaitForSeconds(timeBetweenSpawns); 
        }
    }
    public void RemoveSheepFromList(GameObject sheep)
    {
        sheepList.Remove(sheep);
    }
}
