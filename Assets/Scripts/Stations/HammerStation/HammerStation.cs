using Unity.VisualScripting;
using UnityEngine;

public class HammerStation : Interactable
{
    [SerializeField] private MetalPiece metalPiece;
    public GameObject canvas_HammerAction;
    private bool canHammer;
    private bool isCompleted;
    private PlayerMaterials pMaterials;

    void Start()
    {
        metalPiece.onPieceCompleted = FinishedHammerAction;
    }
    // Update is called once per frame
    void Update()
    {
        if (playerNearby &&
            canHammer &&
            !isCompleted &&
            IS_Manager.instance.inputs.Player.Interact.WasPressedThisFrame())
        {
            Debug.Log("HammerStation activated");

            pMaterials.ironAmount--;
            IS_Manager.instance.inputs.Player.Disable();
            canvas_HammerAction.SetActive(true);
        }
    }

    private void FinishedHammerAction()
    {
        canvas_HammerAction.SetActive(false);
        isCompleted = true;

        IS_Manager.instance.inputs.Player.Enable();
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);

        if (other != null && other.CompareTag("Player"))
        {
            if (pMaterials == null) pMaterials = other.GetComponent<PlayerMaterials>();
            if (pMaterials.ironAmount >= 1) canHammer = true;
        }
    }
}