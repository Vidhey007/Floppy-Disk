using UnityEngine;

public class DiskScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrenght = 10f;
    public LogicManager logic;
    public bool birdIsAlive;

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicManager>();

        birdIsAlive = true;

        if (myRigidbody == null)
            Debug.LogWarning("myRigidbody is not assigned in the Inspector!");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space pressed, birdIsAlive = " + birdIsAlive);

            if (birdIsAlive)
            {
                myRigidbody.linearVelocity = Vector2.up * flapStrenght;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collided with " + collision.gameObject.name);

        logic.gameOver();
        birdIsAlive = false;
    }
}