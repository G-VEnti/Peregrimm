using UnityEngine;

public class FinishZone : MonoBehaviour
{
    public GameObject canvas_Finish;
    void OnTriggerEnter(Collider other)
    {
        if (other != null && other.CompareTag("Player"))
        {
            canvas_Finish.SetActive(true);
            IS_Manager.instance.inputs.Player.Disable();
            IS_Manager.instance.inputs.UI.Enable();
        }
    }
}
