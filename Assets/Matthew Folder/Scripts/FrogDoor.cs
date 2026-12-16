using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class FrogDoor : MonoBehaviour
{

    public bool frogCTXPressed = false;
    public PlayerMovement pm;
    public Door door;

    private void Start()
    {
        door = GameObject.FindWithTag("doormanager").GetComponent<Door>();
    }


    public void Doorpresser(InputAction.CallbackContext ctx)
    {

        if (ctx.started && pm.isPrincess == false)
        {
            frogCTXPressed = true;
        }

        if (ctx.canceled)
        {
            frogCTXPressed = false;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && frogCTXPressed == true && pm.isPrincess == false)
        {
            door.frogInDoor = true;
        }
    }
}
