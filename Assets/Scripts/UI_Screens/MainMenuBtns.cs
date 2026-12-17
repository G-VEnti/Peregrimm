using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuBtns : MonoBehaviour
{
    public GameObject creditsPanel;
    public void OnClickPlay()
    {
        IS_Manager.instance.inputs.Player.Enable();
        IS_Manager.instance.inputs.UI.Disable();

        SceneManager.LoadScene("MainScene");
    }

    public void OnClickOpenManual()
    {
        ManualManager.instance.OpenManual();
    }

    public void OnClickOpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void OnClickExit()
    {
        Application.Quit();
    }
}
