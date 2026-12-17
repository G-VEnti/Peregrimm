using UnityEngine;
using UnityEngine.SceneManagement;
public class SoundManager : SingletonClass<SoundManager>
{
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaJuego;
    [SerializeField] AudioClip arrowSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.Player.Attack.WasPressedThisFrame()) source.PlayOneShot(arrowSound);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip clip = scene.name switch
        {
            "MainMenu" => musicaMenu,
            "MainScene" => musicaJuego,
            _ => source.clip
        };

        if (source.clip == clip && source.isPlaying) return;

        source.clip = clip;
        source.Play();
    }
}
