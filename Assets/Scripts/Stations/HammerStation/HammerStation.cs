using Unity.VisualScripting;
using UnityEngine;

public class HammerStation : Interactable
{
    [SerializeField] private MetalPiece metalPiece;
    public GameObject canvas_HammerAction;
    private bool canHammer;
    private bool isCompleted;
    private PlayerMaterials pMaterials;
    private PlayerMovement pMovement;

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

            pMaterials.ironAmount -= 10;
            pMaterials.copperAmount -= 10;
            IS_Manager.instance.inputs.Player.Disable();
            IS_Manager.instance.inputs.UI.Enable();
            canvas_HammerAction.SetActive(true);
        }

        if (IS_Manager.instance.inputs.UI.Cancel.WasPressedThisFrame() && canvas_HammerAction.activeInHierarchy) EarlyFinish();
    }

    public void EarlyFinish()
    {
        IS_Manager.instance.inputs.Player.Enable();
        IS_Manager.instance.inputs.UI.Disable();
        canvas_HammerAction.SetActive(false);

        pMaterials.ironAmount += 10;
        pMaterials.copperAmount += 10;
    }

    private void FinishedHammerAction()
    {
        canvas_HammerAction.SetActive(false);
        isCompleted = true;

        IS_Manager.instance.inputs.Player.Enable();
        IS_Manager.instance.inputs.UI.Disable();

        pMovement.jumpUnlocked = true;
    }

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);

        if (other != null && other.CompareTag("Player"))
        {
            if (pMaterials == null)
            {
                pMaterials = other.GetComponent<PlayerMaterials>();
                pMovement = other.GetComponent<PlayerMovement>();                
            } 
            if (pMaterials.ironAmount >= 10 && pMaterials.copperAmount >= 10) canHammer = true;
        }
    }
}