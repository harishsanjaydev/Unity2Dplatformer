using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField]private Transform PreviousRoom;
    [SerializeField]private Transform nextRoom;
    [SerializeField]private CameraControl cam;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            SceneManager.LoadScene("Level 1");
            if (collision.transform.localScale.x < transform.localScale.x)
            {
                cam.MovetoNewRoom(nextRoom);
            }
            else
            cam.MovetoNewRoom(PreviousRoom);
        }
    }
}
