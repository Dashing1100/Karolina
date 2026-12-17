using UnityEngine;
using UnityEngine.InputSystem;

public class DialogActivation : MonoBehaviour
{
    public GameObject Sign;
    public DialogBox db;

    bool Inside;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void ActivateSign(InputAction.CallbackContext ctx)
    {
        if (ctx.started && Inside == true && db.gameObject.activeSelf == false)
        {
            db.StartDialog();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Inside = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Inside = false;
    }
}
