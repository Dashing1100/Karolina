using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PrincessDoor : MonoBehaviour
{

    public bool princessCTXPressed = false;
    public PlayerMovement pm;
    public Door door;

    private void Start()
    {
        door = GameObject.FindWithTag("doormanager").GetComponent<Door>();
    }


    public void Doorpresser(InputAction.CallbackContext ctx)
    {

        if (ctx.started && pm.isPrincess == true)
        {
            princessCTXPressed = true;
        }

        if (ctx.canceled)
        {
            princessCTXPressed = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Player") && princessCTXPressed == true && pm.isPrincess == true)
        {
            door.princessInDoor = true;
        }
    }
}
