using UnityEngine;

public class birdBehaviourScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float flapstrength;
    public LogicScript logic;
    public bool isDead;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.name = "Bird";
        rb = GetComponent<Rigidbody2D>();
        logic = GameObject.FindWithTag("Logic").GetComponent<LogicScript>();
        transform.position += new Vector3(-20, 0, 0) * Time.deltaTime;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && isDead == false)
        {
            rb.linearVelocity = Vector2.up * flapstrength;
        }
        if (transform.position.y > 20 || transform.position.y < -20)
        {
            logic.GameOver.SetActive(true);
            isDead = true;
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        logic.GameOver.SetActive(true);
        isDead = true;
    }
    void OutofBounds()
    {
        logic.GameOver.SetActive(true);
        isDead = true;
    }

}
