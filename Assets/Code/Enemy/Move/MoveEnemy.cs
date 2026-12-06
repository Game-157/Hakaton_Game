using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEnemy : MonoBehaviour
{
    [Header("Точки патруля (мировые координаты)")]
    [SerializeField] private Vector2[] waypoints = new Vector2[]
    {
        new Vector2(-100f, 0f),
        new Vector2(100f, 0f)
    };

    [Header("Настройки")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool pingPong = true;
    [SerializeField] private float waitAtPoint = 0.5f;

    [Header("Спрайты врага")]
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    private SpriteRenderer spriteRenderer;

    private int currentIndex = 0;
    private int direction = 1;
    private float waitTimer = 0f;

    private Vector2 lastDirection = Vector2.down;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        // Если стоим на паузе в точке — ждём
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        // Определяем цель
        Vector2 target = waypoints[currentIndex];
        Vector2 current = transform.position;

        // Определяем направление движения
        Vector2 movement = (target - current).normalized;

        if (movement != Vector2.zero)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
            {
                lastDirection = movement.x > 0
                    ? Vector2.right
                    : Vector2.left;
            }
            else
            {
                lastDirection = movement.y > 0
                    ? Vector2.up
                    : Vector2.down;
            }

            UpdateSprite();
        }

        // Движемся к цели
        transform.position = Vector2.MoveTowards(
            current,
            target,
            speed * Time.deltaTime
        );

        // Проверяем, дошли ли до точки
        if (Vector2.Distance(transform.position, target) < 0.01f)
        {
            waitTimer = waitAtPoint;
            AdvanceIndex();
        }
    }

    private void UpdateSprite()
    {
        if (lastDirection == Vector2.up)
            spriteRenderer.sprite = upSprite;
        else if (lastDirection == Vector2.down)
            spriteRenderer.sprite = downSprite;
        else if (lastDirection == Vector2.left)
            spriteRenderer.sprite = leftSprite;
        else if (lastDirection == Vector2.right)
            spriteRenderer.sprite = rightSprite;
    }

    private void AdvanceIndex()
    {
        if (pingPong)
        {
            currentIndex += direction;

            if (currentIndex >= waypoints.Length)
            {
                currentIndex = waypoints.Length - 2;
                direction = -1;
            }
            else if (currentIndex < 0)
            {
                currentIndex = 1;
                direction = 1;
            }
        }
        else
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
    }

    // Отображение маршрута в Scene View
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2)
            return;

        Gizmos.color = Color.red;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Gizmos.DrawSphere(waypoints[i], 0.3f);

            int next = (i + 1) % waypoints.Length;

            if (!pingPong && next == 0)
                Gizmos.color = Color.yellow;

            Gizmos.DrawLine(waypoints[i], waypoints[next]);

            Gizmos.color = Color.red;
        }
    }
}
