using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image fill;
    public float showTime = 2f;

    private Enemy enemy;
    private Canvas canvas;
    private int lastHealth;
    private float showTimer;

    void Awake()
    {
        enemy = GetComponentInParent<Enemy>();
        canvas = GetComponent<Canvas>();
    }

    void Start()
    {
        lastHealth = enemy.CurrentHealth;
    }

    void Update()
    {
        if (enemy.CurrentHealth < lastHealth)
        {
            lastHealth = enemy.CurrentHealth;
            showTimer = showTime;
            fill.fillAmount = (float)enemy.CurrentHealth / enemy.maxHealth;
        }

        showTimer -= Time.deltaTime;
        canvas.enabled = showTimer > 0;
    }
}
