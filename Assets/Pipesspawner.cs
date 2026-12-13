using Unity.VisualScripting;
using UnityEngine;

public class Pipesspawner : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2;
    private float time = 0; 
    public float heightOffset = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (time < spawnRate)
        {
            time += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            time = 0; // Reset the timer
        }
    }
    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        
        Instantiate(pipePrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0) , transform.rotation);

    }

}
