using UnityEngine;

public class MainMusicScript : MonoBehaviour
{


    public static MainMusicScript instance;
    public AudioSource audioSource; 
    public AudioClip menuMusic;    

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 

            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.clip = menuMusic;
            audioSource.loop = true;         
            audioSource.playOnAwake = true;  
            audioSource.Play();
        }
        else
        {
            Destroy(gameObject); 
        }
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
