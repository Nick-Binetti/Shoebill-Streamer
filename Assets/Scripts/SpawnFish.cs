using UnityEngine;

public class SpawnFish : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnAreaPrefab;

    [SerializeField]
    private GameObject fishPrefab;

    private float maxXPos;
    private float minXPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minXPos = (spawnAreaPrefab.transform.localScale.x/2) * -1; // left side of rect
        maxXPos = (spawnAreaPrefab.transform.localScale.x/2); // right side of rect
    }

    // Update is called once per frame
    void Update()
    {
        float randFishPos = Random.Range(minXPos, maxXPos);
        Vector3 spawnPos = new Vector3(randFishPos, spawnAreaPrefab.transform.position.y, 0);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(fishPrefab, spawnPos, Quaternion.identity);   
        }
    }
}
