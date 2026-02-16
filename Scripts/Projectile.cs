using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]float speed;
    private Animator anim;
    private BoxCollider2D boxcollider;
    private float Direction;
    private bool hit;
    private float lifetime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
       anim=GetComponent<Animator>();
       boxcollider=GetComponent<BoxCollider2D>(); 
    }

    // Update is called once per frame
    void Update()
    {
        if(hit) return;
        float movementSpeed=speed*Time.deltaTime * Direction;
        transform.Translate(movementSpeed,0,0);
        lifetime+=Time.deltaTime;
        if (lifetime > 5)
        {
            gameObject.SetActive(false);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Hit object: " + collision.name);
        Debug.Log("HIt");
        hit=true;
        boxcollider.enabled=false;
        anim.SetTrigger("Explode");

        if(collision.tag=="Enemy")
            collision.GetComponentInParent<Healthsystem>()?.TakeDamage(1);

    }
    public void SetDirections(float _Direction)
    {
        lifetime=0;
        Direction=_Direction;
        gameObject.SetActive(true);
        hit=false;
        boxcollider.enabled=true;
        float localScaleX=transform.localScale.x;
        if (Mathf.Sign(localScaleX) != _Direction)
        {
            localScaleX=-localScaleX;
        }
        transform.localScale = new Vector3(localScaleX,transform.localScale.y,transform.localScale.z);

    }
    private void DeActivate()
    {
        gameObject.SetActive(false);
    }
}
