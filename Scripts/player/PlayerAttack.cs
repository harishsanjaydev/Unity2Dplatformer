using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField]private float AttackCooldown;
    [SerializeField] private GameObject[] BloodSlash;
    [SerializeField] private Transform firepoint;
    [SerializeField]private AudioClip fireballSound;
    private float CoolDownTimer=Mathf.Infinity;
    private PlayerMovement movement;
    private Animator anim;

    // Update is called once per frame
    void Awake()
    {
        movement=GetComponent<PlayerMovement>();
        anim=GetComponent<Animator>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && CoolDownTimer > AttackCooldown && movement.CanAttack())
        {
            Attack();
        }
        CoolDownTimer+=Time.deltaTime;
    }
    private void Attack()
    {
        sManager.instance.PlaySound(fireballSound);
        anim.SetTrigger("Attack");
        CoolDownTimer=0;
        BloodSlash[FindFireBall()].transform.position=firepoint.position;
        BloodSlash[FindFireBall()].GetComponent<Projectile>().SetDirections(Mathf.Sign(transform.localScale.x));
    }
    private int FindFireBall()
    {
        for(int i=0; i < BloodSlash.Length; i++)
        {
            if(!BloodSlash[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
