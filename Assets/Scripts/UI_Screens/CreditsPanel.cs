using UnityEngine;

public class CreditsPanel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.UI.Cancel.WasPressedThisFrame()) CloseCredits();
    }

    public void CloseCredits()
    {
        gameObject.SetActive(false);
    }
}
