using UnityEngine;
using System.Collections;

public class Firetrap : MonoBehaviour
{
    [SerializeField] private float damage;

    [Header("Firetrap Timers")]
    [SerializeField] private float activationDelay;
    [SerializeField] private float activeTime;
    [Header("SFX")]
    [SerializeField] private AudioClip firetrap;
    private Animator anim;
    private SpriteRenderer spriteRend;

    private bool triggered; 
    private bool active; 

    private void Awake()
    {
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            if (!triggered)
                StartCoroutine(ActivateFiretrap());
                collision.GetComponent<Healthsystem>().TakeDamage(damage);

            if (active)
                collision.GetComponent<Healthsystem>().TakeDamage(damage);
        }
    }
    private IEnumerator ActivateFiretrap()
    {
        
        triggered = true;
        spriteRend.color = Color.red; 

        
        yield return new WaitForSeconds(activationDelay);
        sManager.instance.PlaySound(firetrap);
        spriteRend.color = Color.white; 
        active = true;
        anim.SetBool("active", true);

        
        yield return new WaitForSeconds(activeTime);
        active = false;
        triggered = false;
        anim.SetBool("active", false);
    }
}