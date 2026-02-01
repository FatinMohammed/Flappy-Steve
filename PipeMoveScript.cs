using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float deadZone = -45;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Time.timeScale == 0f) {
            return;
        }
        
        transform.position = transform.position + (Vector3.left * moveSpeed ) ;
        if(transform.position.x < deadZone)
        {
            Debug.Log("Pipe Deleted");
            Destroy(gameObject);
        }
        
    }
}
