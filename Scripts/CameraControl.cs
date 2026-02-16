using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField]private float speed;
    [SerializeField]private Transform player;
    [SerializeField]private float aheadDistance;
    [SerializeField]private float cameraSpeed;
    private float lookAhead;
    private float Camerapos;
    private Vector3 velocity = Vector3.zero;

    void Update()
    {
        //transform.position=Vector3.SmoothDamp(transform.position,new Vector3(Camerapos,transform.localScale.y,transform.localScale.z),ref velocity,speed);

        //Follow Player
        transform.position=new Vector3(player.position.x,transform.position.y,transform.position.z);
        lookAhead=Mathf.Lerp(lookAhead,(aheadDistance*player.localScale.x),Time.deltaTime*cameraSpeed);    
    }
    public void MovetoNewRoom(Transform _newRoom)
    {
        Camerapos = _newRoom.position.x;
    }
}
