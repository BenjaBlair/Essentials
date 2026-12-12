using UnityEngine;
using System.Collections;

public class playerActions : MonoBehaviour
{
    public Transform keySpace;
    public Transform keyBackSpace;
    public Transform keyFrontSpace;

    private bool canInteract = true;
    
    void Update()
    {
        useItem();
        Interact();
        Pause();
    }

    void useItem()
    {
        if (Input.GetButtonDown("E"))
        {
            keySpace.position = keyFrontSpace.position;
        }

        if (Input.GetButtonUp("E"))
        {
            keySpace.position = keyBackSpace.position;
        }
    }

    void Interact()
    {
        if (canInteract)
        {
            if (Input.GetButtonDown("F"))
            {
                GameManager.Instance.Interact(true);
            }

            if (Input.GetButtonUp("F"))
            {
                GameManager.Instance.Interact(false);
                StartCoroutine(InteractCooldown(6.0f));
            }
        }
    }

    IEnumerator InteractCooldown(float time)
    {
        canInteract = false;
        yield return new WaitForSeconds(time);
        canInteract = true;
    }

    void Pause()
    {
        if (Input.GetButtonDown("Esc"))
        {
            GameManager.Instance.PauseGame();
        }
    }
}
