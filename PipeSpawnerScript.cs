using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{

    public GameObject pipe;
    public float spawnRate = 5; 
    //private float timer = 0;
    public float heightOffset = 3f;

    //
    private GameObject lastPipe;
    public float desiredDistance = 27f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
    
        if (lastPipe == null)
        {
            spawnPipe(); 
        }
        else
        {
            if (transform.position.x >= lastPipe.transform.position.x + desiredDistance)
            {
                spawnPipe();
            }
        }



    }
    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;


        float newX = transform.position.x;
        if (lastPipe != null)
        {
            newX = lastPipe.transform.position.x + desiredDistance; 
        }

        GameObject newPipe = Instantiate(pipe, new Vector3(newX, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
        lastPipe = newPipe;

    }
}
