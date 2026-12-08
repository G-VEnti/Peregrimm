using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New page", menuName = "Manual/Page")]
public class ManualPage : ScriptableObject
{
    public string pageID;         
    public Sprite pageSprite;
    public Image image;
    public bool unlockedByDefault;

    public bool isUnlocked;
}
