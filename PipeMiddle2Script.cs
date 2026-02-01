using UnityEngine;

public class PipeMiddle2Script : MonoBehaviour
{

    public LogicScript2 logic2;
    private bool score = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic2 = GameObject.FindGameObjectWithTag("Logic2").GetComponent<LogicScript2>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 3)
        {
            logic2.addScore2(1);
            score = true;
        }
       
    }
}
