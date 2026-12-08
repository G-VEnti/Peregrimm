using UnityEngine;

public class HRotation : MonoBehaviour
{
    public float hRotSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.localEulerAngles += new Vector3(0, IS_Manager.instance.inputs.Player.Look.ReadValue<Vector2>().x * hRotSpeed, 0);
    }
}
