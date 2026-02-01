

using UnityEngine;

public class Steve2Script : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStength;
    public LogicScript2 logic;
    public bool steveIsAlive = true;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        logic = GameObject.FindGameObjectWithTag("Logic2").GetComponent<LogicScript2>();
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
        if (LogicScript2.instance.shieldActive)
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