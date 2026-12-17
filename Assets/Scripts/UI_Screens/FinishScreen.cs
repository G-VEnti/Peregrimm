using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishScreen : MonoBehaviour
{
    public GameObject canvas_Finish;

    void Start()
    {
        canvas_Finish.SetActive(false);
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }    
}
