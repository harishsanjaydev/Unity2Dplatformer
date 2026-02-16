using UnityEngine;



public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxcollider;
    private float JumpCoolDown;
    float HorizontalInput;
    [SerializeField] private float speed=3f ;
    [SerializeField] private float jump=3f ;
    [SerializeField] private LayerMask groundlayer;
    [SerializeField] private LayerMask wallLayer;
    [Header("SFX")]
    [SerializeField] private AudioClip jumpSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim =GetComponent<Animator>();
      body=GetComponent<Rigidbody2D>();
      boxcollider =GetComponent<BoxCollider2D>();
      Debug.Log("test");
    }

    // Update is called once per frame
    void Update()
    {
        
        
        HorizontalInput=Input.GetAxis("Horizontal");
        
       //wallclimbing
        if (JumpCoolDown > 0.2f)
        {
            body.linearVelocity=new Vector2(HorizontalInput*speed, body.linearVelocity.y);
            if(OnWall() && IsGrounded())
            {
                body.gravityScale=0;
                body.linearVelocity=Vector2.zero;
            }
            else
            {
                body.gravityScale=7;
            }
            if (Input.GetKey(KeyCode.Space))
            {
                Jump();
                if(Input.GetKeyDown(KeyCode.Space)&& IsGrounded())
                sManager.instance.PlaySound(jumpSound);
            }
        }
        else
            JumpCoolDown+=Time.deltaTime;

        if (HorizontalInput > 0.01f)
        {
            transform.localScale=new Vector2(3,3);
        }
        else if (HorizontalInput < -0.01f)
        {
            transform.localScale=new Vector2(-3,3);
        }

        

        anim.SetBool("run",HorizontalInput!=0);
        anim.SetBool("Grounded",IsGrounded());
        anim.SetBool("Wallclimbing",OnWall()&&!IsGrounded());
        
        
        print(OnWall());
    }
    private void Jump()
    {
        if (IsGrounded())
        {
            sManager.instance.PlaySound(jumpSound);
            body.linearVelocity =new Vector2(body.linearVelocity.x,jump);
            anim.SetTrigger("Jump");
        }
        else if(OnWall() && !IsGrounded())
        {
            if (HorizontalInput == 0)
            {
                body.linearVelocity=new Vector2(-Mathf.Sign(transform.localScale.x)*10,0);
                transform.localScale=new Vector3(-Mathf.Sign(transform.localScale.x),transform.localScale.y,transform.localScale.z);
                anim.SetTrigger("Jump");
            }
            else
            body.linearVelocity=new Vector2(-Mathf.Sign(transform.localScale.x)*3,6);
            JumpCoolDown=0;
        }  
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
    //checks whether the player is grounded or not
    private bool IsGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxcollider.bounds.center,boxcollider.bounds.size,0,Vector2.down,0.1f,groundlayer);
       return raycastHit.collider!=null; 
    }
    //checks whether the player is on the wall
    private bool OnWall()
    {
        
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxcollider.bounds.center,boxcollider.bounds.size,0,new Vector2(transform.localScale.x,0),0.1f,wallLayer);
       return raycastHit.collider!=null;
    
    }
    public bool CanAttack()
    {
        return HorizontalInput==0 && IsGrounded() && !OnWall();
    }
}
