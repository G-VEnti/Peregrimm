using UnityEngine;

public class IS_Manager : SingletonClass<IS_Manager>
{
    public InputSystem_Actions inputs;
    public Vector2 mouseDelta;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();
        inputs.Player.Disable();

        LockCursorToWindow();
    }

    void Update()
    {
        mouseDelta = inputs.Player.Look.ReadValue<Vector2>();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus) LockCursorToWindow();
    }

    private void LockCursorToWindow()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }
}
