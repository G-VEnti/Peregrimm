using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ManualManager : SingletonClass<ManualManager>
{
    public GameObject canvas;
    private int currentPage = 0;
    public List<GameObject> pages;
    public Image page4Blocker;
    public Image page5Blocker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(canvas);
        canvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.Player.OpenManual.WasPressedThisFrame()) OpenManual();

        if (IS_Manager.instance.inputs.UI.Previous.WasPressedThisFrame()) PreviousPage();

        if (IS_Manager.instance.inputs.UI.Next.WasPressedThisFrame()) NextPage();

        if (IS_Manager.instance.inputs.UI.Cancel.WasPressedThisFrame() ||
            IS_Manager.instance.inputs.UI.OpenManual.WasPressedThisFrame())
            CloseManual();
    }

    public void CloseManual()
    {
        switch (SceneManager.GetActiveScene().name)
        {
            case "MainMenu":
                canvas.SetActive(false);
                break;

            case "MainScene":
                IS_Manager.instance.inputs.Player.Enable();
                IS_Manager.instance.inputs.UI.Disable();

                canvas.SetActive(false);
                break;

            default:
                break;
        }
    }

    public void NextPage()
    {
        currentPage++;
        if (currentPage > pages.Count - 1)
        {
            currentPage = 0;
        }

        ShowPage();
    }
    public void PreviousPage()
    {
        currentPage--;
        if (currentPage < 0)
        {
            currentPage = pages.Count - 1;
        }

        ShowPage();
    }

    public void OpenManual()
    {
        IS_Manager.instance.inputs.Player.Disable();
        IS_Manager.instance.inputs.UI.Enable();

        canvas.SetActive(true);

        ShowPage();
    }

    void ShowPage()
    {
        foreach (var item in pages) item.SetActive(false);
        pages[currentPage].SetActive(true);
    }
}
