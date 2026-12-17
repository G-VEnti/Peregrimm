using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PauseMenuBtns : MonoBehaviour
{
    public GameObject pauseCanvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.Player.Escape.WasPressedThisFrame()) OpenPauseMenu();

        if (IS_Manager.instance.inputs.UI.Cancel.WasPressedThisFrame()) ClosePauseMenu();
    }

    public void OnClickClosePauseMenu()
    {
        ClosePauseMenu();
    }

    public void OnClickOpenManual()
    {
        ManualManager.instance.OpenManual();
    }

    public void OnClickExit()
    {
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
        IS_Manager.instance.inputs.Player.Disable();
        IS_Manager.instance.inputs.UI.Enable();
    }

    public void OpenPauseMenu()
    {
        Time.timeScale = 0f;
        IS_Manager.instance.inputs.Player.Disable();
        IS_Manager.instance.inputs.UI.Enable();

        pauseCanvas.SetActive(true);
    }

    public void ClosePauseMenu()
    {
        Time.timeScale = 1f;

        IS_Manager.instance.inputs.Player.Enable();
        IS_Manager.instance.inputs.UI.Disable();

        pauseCanvas.SetActive(false);
    }
}
