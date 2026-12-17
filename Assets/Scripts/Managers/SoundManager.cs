using UnityEngine;

public class SoundManager : SingletonClass<SoundManager>
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip arrowSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.Player.Attack.WasPressedThisFrame()) audioSource.PlayOneShot(arrowSound);
    }
}
