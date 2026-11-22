using UnityEngine;

public class InfoStone : MonoBehaviour
{
    public GameObject interactHint;

    void Awake()
    {
        interactHint.SetActive(false);
    }

    void Update()
    {
        if (interactHint.activeInHierarchy && !GameManager.Instance.inEvent)
        {
            if (GameManager.Instance.playerInteracting)
            {
                GameManager.Instance.CrowWarningEvent();
                interactHint.SetActive(false);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            interactHint.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            interactHint.SetActive(false);
        }
    }
}
