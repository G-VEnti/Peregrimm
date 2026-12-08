using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLife : LifeManager
{
    public List<Image> lifeSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxLife = 5;
        currentLife = maxLife;

        DrawLifeSprites();
    }

    // Update is called once per frame
    void Update()
    {
        if (currentLife <= 0) Destroy(gameObject);
    }

    public void DrawLifeSprites()
    {
        foreach (var item in lifeSprites)
        {
            item.enabled = false;
        }

        for (int i = 0; i < currentLife; i++)
        {
            lifeSprites[i].enabled = true;
        }
    }
}
