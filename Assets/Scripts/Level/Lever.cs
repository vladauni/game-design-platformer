using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject[] targets;   // платформи, двері, міст

    private bool isOn;

    public void Interact()
    {
        isOn = !isOn;

        foreach (GameObject t in targets)
            t.SetActive(isOn);
    }
}