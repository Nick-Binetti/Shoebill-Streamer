using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnFish : MonoBehaviour
{
    [SerializeField]
    private GameObject spawnArea;

    [SerializeField]
    private GameObject fishPrefab;

    private float maxXPos;
    private float minXPos;

    [SerializeField]
    private float spawnCooldown = 1.0f;
    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        minXPos = (spawnArea.transform.localScale.x/2 - 0.5f) * -1; // left side of rect
        maxXPos = (spawnArea.transform.localScale.x/2 -0.5f); // right side of rect
    }

    // Update is called once per frame
    void Update()
    {
        //increment timer every frame
        timer += Time.deltaTime;

        //Spawn Fish(on space rn but will be like every sec soon)
        if(timer >= spawnCooldown)
        {
            //Set spawn position
            float randFishPos = Random.Range(minXPos, maxXPos);
            Vector3 spawnPos = new Vector3(randFishPos, spawnArea.transform.position.y, 0);

            //spawn fish
            GameObject fish = Instantiate(fishPrefab, spawnPos, Quaternion.identity);

            //reset spawn timer
            timer = 0.0f;
        }

    }
}
