using UnityEngine;
using System.Collections;



public class Healthsystem : MonoBehaviour
{
    [Header("Health")]
    [SerializeField]private float sHealth;
    [Header("Iframes")]
    [SerializeField]private float idur;
    [SerializeField]private int NOF;
    [Header("Components")]
    [SerializeField] private Behaviour[] components;
    private bool invulnerable;
    [Header("Death Sound")]
    [SerializeField] private AudioClip deathsound;
    [SerializeField] private AudioClip hurtSound;
    private SpriteRenderer sr;
    public float cHealth{get;private set;}
    private Animator anim;
    private bool dead;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
      cHealth=sHealth; 
      anim=GetComponent<Animator>();
      sr=GetComponent<SpriteRenderer>();
    }
    public void TakeDamage(float _Damage)
    {
        cHealth=Mathf.Clamp(cHealth-=_Damage,0,sHealth);
        if (cHealth > 0)
        {
            anim.SetTrigger("hurt");//player hurt
            StartCoroutine(Invulnerablity());
            sManager.instance.PlaySound(hurtSound);
        }
        else
        {
            if(!dead)
            {
                foreach(Behaviour component in components)
                  component.enabled=false;
              anim.SetTrigger("die");//player dead
              dead=true;
              sManager.instance.PlaySound(deathsound);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if(Input.GetKeyDown(KeyCode.E))
        {
           TakeDamage(1); 
        }
        
    }
    public void AddHealth(float _value)
    {
        cHealth=Mathf.Clamp(cHealth+_value,0,sHealth);
    }
    public void Respawn()
  {
    dead=false;
    AddHealth(sHealth);
    anim.ResetTrigger("die");
    anim.Play("idle");
    StartCoroutine(Invulnerablity());
    foreach(Behaviour component in components)
                  component.enabled=true;
    
  }
    private IEnumerator Invulnerablity()
    {
      Physics2D.IgnoreLayerCollision(10,11,true);
      for(int i = 0;i < NOF; i++)
        {
           sr.color=new Color(1,0,0,5.0f); 
           yield return new WaitForSeconds(idur/(NOF*2));
           sr.color=Color.white;
           yield return new WaitForSeconds(idur/(NOF*2));

        }       
      Physics2D.IgnoreLayerCollision(10,11,false);  
    }
}
