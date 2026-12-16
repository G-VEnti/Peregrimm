using UnityEngine;

public class HammerStation : Interactable
{
    // Update is called once per frame
    void Update()
    {
        if (playerNearby && IS_Manager.instance.inputs.Player.Interact.WasPressedThisFrame())
        {
            Debug.Log("HammerStation activated");
        }
    }
}
