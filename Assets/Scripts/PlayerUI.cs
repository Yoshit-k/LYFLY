
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerUI : MonoBehaviour
{
    public PlayerHealth playerHealth;

    [Header("Health Icons")]
    public Image[] hearts;
    public Image heartPrefab;
    public Transform healthContainer;

    [Header("Lives")]
    public TextMeshProUGUI livesText;

    private List<Image> allHearts = new List<Image>();

    void Start()
    {
        // Add existing hearts to the list
        foreach (Image heart in hearts)
        {
            allHearts.Add(heart);
        }
    }

    void Update()
    {
        UpdateHeartCount();
        UpdateHealth();
        UpdateLives();
    }

    void UpdateHeartCount()
    {
        // Create additional hearts when maximum health increases
        while (allHearts.Count < playerHealth.maxHealth)
        {
            Image newHeart = Instantiate(
                heartPrefab,
                healthContainer
            );

            newHeart.enabled = true;
            allHearts.Add(newHeart);
        }
    }

    void UpdateHealth()
    {
        for (int i = 0; i < allHearts.Count; i++)
        {
            allHearts[i].enabled =
                i < playerHealth.currentHealth;
        }
    }

    void UpdateLives()
    {
        livesText.text = "Lives: " +
                         playerHealth.currentLives;
    }
}
