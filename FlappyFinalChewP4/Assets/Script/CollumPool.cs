
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollumPool : MonoBehaviour
{
    public int collumPoolSize = 5;
    public GameObject collumPrefab;
    public float spawnRate = 4f;
    public float collumMin = -1f;
    public float collumMax = 3.5f;

    private GameObject[] collums;
    private Vector2 objectPoolPosition = new Vector2(-15f, 25f);
    private float timeSinceLastSpawned;
    private float spawnXPosition = 10f;
    private int currentCollum = 0;

    // Start is called before the first frame update
    void Start()
    {
        collums = new GameObject[collumPoolSize];
        for (int i = 0; i < collumPoolSize; i++)
        {
            collums[i] = (GameObject)Instantiate(collumPrefab, objectPoolPosition, Quaternion.identity);
        }
    }
    // Update is called once per frame
    void Update()
    {
        timeSinceLastSpawned += Time.deltaTime;

        if (GameControl.instance.gameOver == false && timeSinceLastSpawned >= spawnRate)
        {
            timeSinceLastSpawned = 0;
            float spawnYPosition = Random.Range(collumMin, collumMax);
            collums[currentCollum].transform.position = new Vector2(spawnXPosition, spawnYPosition);
            currentCollum++;
            if (currentCollum >= collumPoolSize)
            {
                currentCollum = 0;
            }
        }
    }
}
