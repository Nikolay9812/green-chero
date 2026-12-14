using System;
using UnityEngine;
using UnityEngine.UI;

// The player's health. Enemies call TakeDamage; at 0 HP she dies and the Game Over screen appears.
// It builds its own HP bar above her head when the game starts, so no UI setup is needed.
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 300;
    public float invincibleTime = 0.6f; // after a hit, ignore damage for this long (and blink)

    public Color barColor = new Color(0.3f, 0.85f, 0.3f);
    public Color barLowColor = new Color(0.9f, 0.25f, 0.2f);

    // GameOverScreen listnens to this
    public static event Action Died;

    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public float flashTime = 0.5f;
    public Image barFill;
    public Text barText;

    private float invincibleTimer;
    private Renderer[] renderers;
    private Color[] originalColors;
    private float flashTimer;


    void Awake()
    {
        CurrentHealth = maxHealth;
        UpdateBar();
    }

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].material.color;
        }
    }

    void Update()
    {
        if (invincibleTimer > 0f) invincibleTimer -= Time.deltaTime;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) ResetColors();
        }
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || invincibleTimer > 0f) return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
        UpdateBar();
        FlashRed();

        if (IsDead) Die();
        else invincibleTimer = invincibleTime;
    }

    void Die()
    {
        // Stop all control: no walking, no shooting
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        PlayerShooter shooter = GetComponent<PlayerShooter>();
        if (shooter != null) shooter.enabled = false;

        Died?.Invoke();
    }

    void UpdateBar()
    {
        float percent = (float)CurrentHealth / maxHealth;
        barFill.fillAmount = percent;
        barFill.color = percent > 0.3f ? barColor : barLowColor;
        barText.text = CurrentHealth.ToString();
    }

    void FlashRed()
    {
        flashTimer = flashTime;

        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = Color.red;
        }
    }

    void ResetColors()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = originalColors[i];
        }
    }
}
