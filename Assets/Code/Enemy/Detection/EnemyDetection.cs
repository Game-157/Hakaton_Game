using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [Header("Параметры конуса")]
    [SerializeField] private float viewDistance = 8f;      // радиус конуса
    [SerializeField] private float viewAngle = 60f;        // угол сектора (полный, не половина)

    [Header("Обнаружение")]
    [SerializeField] private float detectTime = 3f;        // за сколько секунд заполняется
    [SerializeField] private float decaySpeed = 1.5f;      // как быстро падает, если игрок ушёл
    [SerializeField] private LayerMask obstacleMask;       // слои, блокирующие зрение (стены)
    [SerializeField] private LayerMask concealmentMask;    // слои укрытий (кусты)
    [SerializeField] private Transform player;             // ссылка на игрока

    [Header("Визуал (опционально)")]
    [SerializeField] private SpriteRenderer coneRenderer;  // спрайт конуса
    [SerializeField] private Color idleColor = Color.gray;
    [SerializeField] private Color alertColor = Color.red;

    // Текущий прогресс обнаружения 0..1
    public float DetectionProgress { get; private set; }
    public bool IsDetected => DetectionProgress >= 1f;

    private Vector2 facingDir = Vector2.right;

    void Start()
    {
        // Триггеры должны попадать в OverlapBoxAll / Raycast
        Physics2D.queriesHitTriggers = true;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (coneRenderer != null)
            coneRenderer.color = idleColor;
    }

    void Update()
    {
        if (player == null) return;

        facingDir = transform.right;

        if (CanSeePlayer())
        {
            DetectionProgress += Time.deltaTime / detectTime;
            DetectionProgress = Mathf.Clamp01(DetectionProgress);
        }
        else
        {
            DetectionProgress -= Time.deltaTime / detectTime * decaySpeed;
            DetectionProgress = Mathf.Clamp01(DetectionProgress);
        }

        UpdateVisual();

        if (IsDetected)
            OnPlayerDetected();
    }

    /// <summary>
    /// Может ли враг видеть игрока прямо сейчас?
    /// </summary>
    private bool CanSeePlayer()
    {
        Vector2 toPlayer = player.position - transform.position;
        float distance = toPlayer.magnitude;

        // 1. Игрок в радиусе?
        if (distance > viewDistance) return false;

        // 2. Игрок в секторе?
        float angle = Vector2.Angle(facingDir, toPlayer);
        if (angle > viewAngle * 0.5f) return false;

        // 3. Игрок ПОЛНОСТЬЮ внутри куста? → не видит
        if (IsPlayerInsideConcealment()) return false;

        // 4. Стена на линии зрения? → не видит
        Vector2 dir = toPlayer.normalized;
        RaycastHit2D wallHit = Physics2D.Raycast(
            transform.position, dir, distance, obstacleMask);
        if (wallHit.collider != null) return false;

        return true;
    }

    /// <summary>
    /// Игрок полностью внутри хотя бы одного укрытия?
    /// </summary>
    private bool IsPlayerInsideConcealment()
    {
        
        
        if (player == null) return false;

        Collider2D playerCol = player.GetComponent<Collider2D>();
        if (playerCol == null) return false;

        // Все укрытия, с которыми пересекается игрок
        Collider2D[] overlaps = Physics2D.OverlapBoxAll(
            playerCol.bounds.center,
            playerCol.bounds.size,
            0f,
            concealmentMask);

        foreach (var col in overlaps)
        {              
            // Пропускаем коллайдер самого игрока
            if (col.transform == player || col.transform.IsChildOf(player)) continue;

            // На укрытии должен быть компонент Concealment (на объекте или родителе)
            if (col.GetComponentInParent<Concealment>() == null) continue;

           bool inside = IsFullyInside(playerCol.bounds, col.bounds);

            if (inside) return true;
        }    

        return false;
    }

    /// <summary>
    /// Bounds игрока полностью помещается в bounds укрытия?
    /// Проверяем 4 угла прямоугольника игрока.
    /// </summary>
    private bool IsFullyInside(Bounds playerBounds, Bounds bushBounds)
    {
        // Проверяем только X и Y (2D), Z игнорируем
        return playerBounds.min.x >= bushBounds.min.x &&
            playerBounds.max.x <= bushBounds.max.x &&
            playerBounds.min.y >= bushBounds.min.y &&
            playerBounds.max.y <= bushBounds.max.y;
    }

    private void UpdateVisual()
    {
        if (coneRenderer == null) return;
        coneRenderer.color = Color.Lerp(idleColor, alertColor, DetectionProgress);
    }

    private void OnPlayerDetected()
    {
        Debug.Log("Игрок обнаружен!");
    }

    // === Гизмо для редактора ===
    private void OnDrawGizmosSelected()
    {
        Vector2 forward = Application.isPlaying ? facingDir : (Vector2)transform.right;

        Gizmos.color = Color.yellow;
        Vector3 leftBound = Quaternion.Euler(0, 0, viewAngle * 0.5f) * forward;
        Vector3 rightBound = Quaternion.Euler(0, 0, -viewAngle * 0.5f) * forward;
        Gizmos.DrawLine(transform.position, transform.position + leftBound * viewDistance);
        Gizmos.DrawLine(transform.position, transform.position + rightBound * viewDistance);

        int steps = 20;
        Vector3 prev = transform.position + leftBound * viewDistance;
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            float angle = Mathf.Lerp(viewAngle * 0.5f, -viewAngle * 0.5f, t);
            Vector3 point = Quaternion.Euler(0, 0, angle) * forward * viewDistance + (Vector3)transform.position;
            Gizmos.DrawLine(prev, point);
            prev = point;
        }

        if (player != null)
        {
            // Голубая — игрок в кусте (скрыт). Зелёная — видит. Красная — не видит (стена/угол).
            if (Application.isPlaying)
            {
                bool hidden = IsPlayerInsideConcealment();
                Gizmos.color = hidden ? Color.cyan :
                              (CanSeePlayer() ? Color.green : Color.red);
            }
            else
            {
                Gizmos.color = Color.white;
            }
            Gizmos.DrawLine(transform.position, player.position);
        }
    }
}
