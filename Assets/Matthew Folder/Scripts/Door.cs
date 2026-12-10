using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string Level;
    public bool princessInDoor = false;
    public bool frogInDoor = false;
    public void ChangeScene()
    {
        SceneManager.LoadScene(Level);
    }

    public void Doorpresser(InputAction.CallbackContext ctx)
    {

    }
}
