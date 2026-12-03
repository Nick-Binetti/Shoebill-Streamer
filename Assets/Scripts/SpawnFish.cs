using UnityEngine;
using UnityEngine.EventSystems;

public class SpawnFish : MonoBehaviour  
{
    [SerializeField]
    private GameObject spawnArea;

    [SerializeField]
    private GameObject fishPrefab;
    [SerializeField]
    private GameObject bigFishPrefab;
    [SerializeField]
    private GameObject trashPrefab;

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

            float randBigFishPos = Random.Range(minXPos, maxXPos);
            Vector3 bigSpawnPos = new Vector3(randBigFishPos, spawnArea.transform.position.y, 0);

            float randTrashPos = Random.Range(minXPos, maxXPos);
            Vector3 trashSpawnPos = new Vector3(randTrashPos, spawnArea.transform.position.y, 0);

            //spawn fish
            GameObject fish = Instantiate(fishPrefab, spawnPos, new Quaternion(0,0,180,0));
            GameObject bigFish = Instantiate(bigFishPrefab, bigSpawnPos, new Quaternion(0, 0, 180, 0));

            //spawn trash
            GameObject trash = Instantiate(trashPrefab, trashSpawnPos, Quaternion.identity);

            //Make sure you don't see new top layer fish that spawn after you turn on enhanced vision
            if (EnhancedVisionManager.Instance.EnhancedVisionOn)
            {
                fish.GetComponent<Renderer>().enabled = false;
                trash.GetComponent<Renderer>().enabled = false;
                bigFish.GetComponent<Renderer>().enabled = true;
            }
            else
            {
                //make sure you don't see bottom layer fish after turning off enhanced vision
                bigFish.GetComponent<Renderer>().enabled = false;
            }

            //reset spawn timer
            timer = 0.0f;
        }

    }
}
