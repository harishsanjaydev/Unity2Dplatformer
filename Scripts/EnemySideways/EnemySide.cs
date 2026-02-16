using UnityEngine;

public class EnemySide : MonoBehaviour
{
    [SerializeField] private float movementDistance;
    [SerializeField] private float speed;
    [SerializeField] float damage;
    private bool movingleft;
    private float lefte;
    
    private float righte;
    
    
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.tag == "Player")
        {
            collider.GetComponent<Healthsystem>().TakeDamage(damage);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        lefte= transform.position.x - movementDistance;
        righte=transform.position.y + movementDistance;
    }

    // Update is called once per frame
    void Update()
    {
        if (movingleft)
        {
            if (transform.position.x > lefte)
            {
                transform.position=new Vector3(transform.position.x-speed*Time.deltaTime,transform.position.y,transform.position.z);
            }
            else
            {
                movingleft=false;
            }
        }
        else
        {
          if (transform.position.x < righte)
            {
               transform.position=new Vector3(transform.position.x+speed*Time.deltaTime,transform.position.y,transform.position.z); 
            }
            else
            {
                movingleft=true;
            }  
        }
        
    }
}
