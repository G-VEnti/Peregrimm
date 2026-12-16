using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public GameObject keySignCanvas;
    public bool playerNearby = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keySignCanvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            playerNearby = true;
            keySignCanvas.SetActive(playerNearby);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            playerNearby = false;
            keySignCanvas.SetActive(playerNearby);
        }
    }
}
