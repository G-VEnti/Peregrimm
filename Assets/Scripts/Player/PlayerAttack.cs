using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerAttack : MonoBehaviour
{
    public LookAtMouse lookAtMouse;
    public GameObject bullet;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (IS_Manager.instance.inputs.Player.Attack.WasPressedThisFrame())
        {
            Instantiate(bullet, transform.position, Quaternion.LookRotation(lookAtMouse.dir));
        }
    }
}
