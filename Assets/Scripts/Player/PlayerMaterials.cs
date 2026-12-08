using TMPro;
using UnityEngine;

public class PlayerMaterials : MonoBehaviour
{
    [SerializeField] private TMP_Text currentIronTxt;
    public float ironAmount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        currentIronTxt.text = ironAmount.ToString();
    }

}
