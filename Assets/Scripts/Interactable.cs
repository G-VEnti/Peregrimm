using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public GameObject keySign;
    public bool playerNearby = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keySign.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            playerNearby = true;
            keySign.SetActive(playerNearby);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            playerNearby = false;
            keySign.SetActive(playerNearby);
        }
    }
}
