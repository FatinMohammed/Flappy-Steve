using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public static SoundScript instance;

    public AudioSource audioSource;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip pipeSound;
    public AudioClip collisionSound;

    public void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if(instance != this)
        {
            Destroy(gameObject);
     
        }

        
        if(audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlayWin()
    {
        audioSource.PlayOneShot(winSound);
    }

    public void PlayLose() {
        audioSource.PlayOneShot(loseSound);
    }

    public void PlayPipe() {
        audioSource.PlayOneShot(pipeSound);

    }

    public void PlayCollision() {
        audioSource.PlayOneShot(collisionSound);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
