using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    [SerializeField]private float healthvalue;
    [SerializeField]private AudioClip healthgainSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            sManager.instance.PlaySound(healthgainSound);
            collision.GetComponent<Healthsystem>().AddHealth(healthvalue);
            gameObject.SetActive(false);
        }
    }
}
