using UnityEngine;

public class PipesBehaviour : MonoBehaviour
{
    public float speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += (Vector3.left * speed) * Time.deltaTime;
        if (transform.position.x < -30)
        {
            Destroy(gameObject);
        }
    }
}
