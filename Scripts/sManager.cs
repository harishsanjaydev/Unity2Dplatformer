using UnityEngine;

public class sManager : MonoBehaviour
{
    public static sManager instance{get;private set;}
    private AudioSource source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
       source=GetComponent<AudioSource>();
       if(instance==null){
        instance=this;
       DontDestroyOnLoad(gameObject);}
       else if (instance != null &&instance!=this)
        {
            Destroy(gameObject);
        }
    }
    public void PlaySound(AudioClip _sound)
    {
        source.PlayOneShot(_sound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
