using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public PlayerMovement pm;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        anim.SetFloat("Sideways", pm.currentVelocity.x);
        anim.SetFloat("Forward", pm.currentVelocity.z);

        if (IS_Manager.instance.inputs.Player.Attack.WasPressedThisFrame()) anim.Play("Shoot", 0, 0f);
    }
}
