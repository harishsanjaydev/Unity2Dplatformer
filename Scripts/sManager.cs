using UnityEngine;

public class sManager : MonoBehaviour
{
    public static sManager instance{get;private set;}
    private AudioSource soundSource;
    private AudioSource musicSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        soundSource=GetComponent<AudioSource>();
       musicSource=transform.GetChild(0).GetComponent<AudioSource>();
       
       if(instance==null){
        instance=this;
        DontDestroyOnLoad(gameObject);}

       else if (instance != null &&instance!=this)
        {
            Destroy(gameObject);
        }
        ChangeMusicVolume(0);
        ChangeSound(0);
    }
    public void PlaySound(AudioClip _sound)
    {
        soundSource.PlayOneShot(_sound);
    }

    public void ChangeSound(float _change)
    {
        ChangeSourceVolume(1,"soundVolume",_change,soundSource);
        
    }
    public void ChangeMusicVolume(float _change)
    {
      ChangeSourceVolume(0.1f,"musicVolume",_change,musicSource);
    }

    private void ChangeSourceVolume(float basevolume,string volumeName,float change,AudioSource source)
    {
        float currentvolume=PlayerPrefs.GetFloat(volumeName,1);
        currentvolume+=change;

        if(currentvolume>1)
            currentvolume=0;
        else if(currentvolume<0)
            currentvolume=1;

        float FinalVolume=currentvolume*basevolume;
        source.volume=FinalVolume;

        PlayerPrefs.SetFloat(volumeName,currentvolume);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
