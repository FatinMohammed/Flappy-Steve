using UnityEngine;

public class SteveScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStength;
    public LogicScript logic;
    public bool steveIsAlive = true;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && steveIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStength;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (LogicScript.instance.shieldActive)
        {
            Debug.Log("Shield absorbed the collision!");
            return;
        }

        SoundScript.instance.PlayCollision();
        steveIsAlive = false;
        SoundScript.instance.PlayLose();
        logic.GameOver();
    }
}