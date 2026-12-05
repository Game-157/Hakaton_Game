using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProtoMoveEnemy : MonoBehaviour
{
    [Header("Точки патруля (мировые координаты)")]
    [SerializeField] private Vector2[] waypoints = new Vector2[]
    {
        new Vector2(-100f, 0f),
        new Vector2(100f, 0f)
    };

    [Header("Настройки")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool pingPong = true;   // туда-обратно
    [SerializeField] private float waitAtPoint = 0.5f; // пауза в точке

    private int currentIndex = 0;
    private int direction = 1;       // +1 вперёд, -1 назад (для pingPong)
    private float waitTimer = 0f;

    void Update()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        // Если стоим на паузе в точке — ждём
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        // Куда идём
        Vector2 target = waypoints[currentIndex];
        Vector2 current = transform.position;

        // Двигаемся к цели
        transform.position = Vector2.MoveTowards(current, target, speed * Time.deltaTime);

        // Дошли до точки?
        if (Vector2.Distance(transform.position, target) < 0.01f)
        {
            waitTimer = waitAtPoint; // пауза
            AdvanceIndex();
        }
    }

    private void AdvanceIndex()
    {
        if (pingPong)
        {
            // Туда-обратно: 0 → 1 → 2 → 1 → 0 → 1 ...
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
            // По кругу: 0 → 1 → 2 → 0 → 1 ...
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
    }

    // Рисуем путь в редакторе (видно в Scene view)
    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Gizmos.color = Color.red;
        for (int i = 0; i < waypoints.Length; i++)
        {
            Gizmos.DrawSphere(waypoints[i], 0.3f);

            // Линия к следующей точке
            int next = (i + 1) % waypoints.Length;
            if (!pingPong && next == 0) Gizmos.color = Color.yellow; // замыкающая линия
            Gizmos.DrawLine(waypoints[i], waypoints[next]);
            Gizmos.color = Color.red;
        }
    }
}
