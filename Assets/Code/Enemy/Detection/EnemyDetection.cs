using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [Header("Параметры конуса")]
    [SerializeField] private float viewDistance = 8f;
    [SerializeField] private float viewAngle = 60f;
    [SerializeField] private int coneSegments = 40;
    [SerializeField] private SpriteRenderer enemySprite;

    [Header("Обнаружение")]
    [SerializeField] private float detectTime = 3f;
    [SerializeField] private float decaySpeed = 1.5f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask concealmentMask;
    [SerializeField] private Transform player;

    [Header("Цвет конуса")]
    [SerializeField] private Color idleColor = new Color(1f, 1f, 1f, 0.2f);
    [SerializeField] private Color alertColor = new Color(1f, 0f, 0f, 0.35f);

    [Header("Отображение")]
    [SerializeField] private string sortingLayer = "Default";
    [SerializeField] private int sortingOrder = 5;

    [Header("Завершение игры")]
    [SerializeField] private EndingMenu endingMenu;

    public float DetectionProgress { get; private set; }
    public bool IsDetected => DetectionProgress >= 1f;

    private Vector2 facingDir = Vector2.right;
    private Vector2 previousPosition;

    private Mesh coneMesh;
    private MeshRenderer coneRenderer;
    private Material coneMaterial;
    private Transform coneTransform;

    void Start()
    {
        Physics2D.queriesHitTriggers = true;

        if (enemySprite == null)
            enemySprite = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                player = p.transform;
        }

        previousPosition = transform.position;

        CreateCone();
        UpdateVisual();
    }

    void Update()
    {
        if (player == null)
            return;

        UpdateFacingDirection();

        if (CanSeePlayer())
        {
            DetectionProgress += Time.deltaTime / detectTime;
        }
        else
        {
            DetectionProgress -= Time.deltaTime / detectTime * decaySpeed;
        }

        DetectionProgress = Mathf.Clamp01(DetectionProgress);

        UpdateVisual();

        if (IsDetected)
            OnPlayerDetected();
    }

    // =========================================
    // НАПРАВЛЕНИЕ КОНУСА
    // =========================================

    private void UpdateFacingDirection()
    {
        Vector2 currentPosition = transform.position;
        Vector2 movement = currentPosition - previousPosition;

        if (movement.sqrMagnitude > 0.0001f)
            facingDir = movement.normalized;

        previousPosition = currentPosition;

        float angle = Mathf.Atan2(facingDir.y, facingDir.x) * Mathf.Rad2Deg;

        coneTransform.localRotation = Quaternion.Euler(0f, 0f, angle);

        float offset = 0f;

        if (enemySprite != null)
        {
            Bounds bounds = enemySprite.bounds;

            float x = Mathf.Abs(facingDir.x) > 0.0001f
                ? bounds.extents.x / Mathf.Abs(facingDir.x)
                : float.PositiveInfinity;

            float y = Mathf.Abs(facingDir.y) > 0.0001f
                ? bounds.extents.y / Mathf.Abs(facingDir.y)
                : float.PositiveInfinity;

            offset = Mathf.Min(x, y);
        }

        coneTransform.position = (Vector2)transform.position + facingDir * offset;
    }

    // =========================================
    // СОЗДАНИЕ КОНУСА
    // =========================================

    private void CreateCone()
    {
        // Создаём отдельный объект для конуса
        GameObject coneObject = new GameObject("VisionCone");

        coneTransform = coneObject.transform;

        // Привязываем конус к врагу
        coneTransform.SetParent(transform, false);

        coneTransform.localPosition = Vector3.zero;
        coneTransform.localRotation = Quaternion.identity;

        // Создаём Mesh
        coneMesh = new Mesh();
        coneMesh.name = "Procedural Vision Cone";

        MeshFilter meshFilter = coneObject.AddComponent<MeshFilter>();
        meshFilter.mesh = coneMesh;

        coneRenderer = coneObject.AddComponent<MeshRenderer>();

        // Материал конуса
        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Unlit/Transparent");

        coneMaterial = new Material(shader);
        coneRenderer.material = coneMaterial;

        coneRenderer.sortingLayerName = sortingLayer;
        coneRenderer.sortingOrder = sortingOrder;

        GenerateConeMesh();
    }

    private void GenerateConeMesh()
    {
        int segments = Mathf.Max(3, coneSegments);

        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        // Центральная точка конуса
        vertices[0] = Vector3.zero;

        float halfAngle = viewAngle * 0.5f;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -halfAngle + viewAngle * i / segments;

            float radians = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radians) * viewDistance;
            float y = Mathf.Sin(radians) * viewDistance;

            vertices[i + 1] = new Vector3(x, y, 0f);
        }

        // Создаём треугольники
        for (int i = 0; i < segments; i++)
        {
            int index = i * 3;

            triangles[index] = 0;
            triangles[index + 1] = i + 1;
            triangles[index + 2] = i + 2;
        }

        coneMesh.Clear();
        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        coneMesh.RecalculateBounds();
    }

    // =========================================
    // ОБНАРУЖЕНИЕ ИГРОКА
    // =========================================

    private bool CanSeePlayer()
    {
        float offset = 0f;

        if (enemySprite != null)
        {
            Bounds bounds = enemySprite.bounds;

            float x = Mathf.Abs(facingDir.x) > 0.0001f
                ? bounds.extents.x / Mathf.Abs(facingDir.x)
                : float.PositiveInfinity;

            float y = Mathf.Abs(facingDir.y) > 0.0001f
                ? bounds.extents.y / Mathf.Abs(facingDir.y)
                : float.PositiveInfinity;

            offset = Mathf.Min(x, y);
        }

        Vector2 origin = (Vector2)transform.position + facingDir * offset;

        Vector2 toPlayer = (Vector2)player.position - origin;

        float distance = toPlayer.magnitude;

        if (distance > viewDistance)
            return false;

        float angle = Vector2.Angle(facingDir, toPlayer);

        if (angle > viewAngle * 0.5f)
            return false;

        if (IsPlayerInsideConcealment())
            return false;

        Vector2 dir = toPlayer.normalized;

        RaycastHit2D wallHit = Physics2D.Raycast(
            origin,
            dir,
            distance,
            obstacleMask
        );

        if (wallHit.collider != null)
            return false;

        return true;
    }

    // =========================================
    // ПРОВЕРКА КУСТОВ
    // =========================================

    private bool IsPlayerInsideConcealment()
    {
        if (player == null)
            return false;

        Collider2D playerCol = player.GetComponent<Collider2D>();

        if (playerCol == null)
            return false;

        Collider2D[] overlaps = Physics2D.OverlapBoxAll(
            playerCol.bounds.center,
            playerCol.bounds.size,
            0f,
            concealmentMask
        );

        foreach (var col in overlaps)
        {
            if (col.transform == player ||
                col.transform.IsChildOf(player))
                continue;

            if (col.GetComponentInParent<Concealment>() == null)
                continue;

            bool inside = IsFullyInside(
                playerCol.bounds,
                col.bounds
            );

            if (inside)
                return true;
        }

        return false;
    }

    private bool IsFullyInside(Bounds playerBounds, Bounds bushBounds)
    {
        return playerBounds.min.x >= bushBounds.min.x &&
               playerBounds.max.x <= bushBounds.max.x &&
               playerBounds.min.y >= bushBounds.min.y &&
               playerBounds.max.y <= bushBounds.max.y;
    }

    // =========================================
    // ВИЗУАЛ КОНУСА
    // =========================================

    private void UpdateVisual()
    {
        if (coneMaterial == null)
            return;

        coneMaterial.color = Color.Lerp(
            idleColor,
            alertColor,
            DetectionProgress
        );
    }

    // =========================================
    // ПОРАЖЕНИЕ ИГРОКА
    // =========================================

    private void OnPlayerDetected()
    {
        Debug.Log("Игрок обнаружен!");

        if (endingMenu != null)
            endingMenu.LossGame();
    }

    // =========================================
    // GIZMOS
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Vector2 forward = Application.isPlaying
            ? facingDir
            : (Vector2)transform.right;

        Gizmos.color = Color.yellow;

        Vector3 leftBound =
            Quaternion.Euler(0, 0, viewAngle * 0.5f) * forward;

        Vector3 rightBound =
            Quaternion.Euler(0, 0, -viewAngle * 0.5f) * forward;

        Gizmos.DrawLine(
            transform.position,
            transform.position + leftBound * viewDistance
        );

        Gizmos.DrawLine(
            transform.position,
            transform.position + rightBound * viewDistance
        );

        int steps = 20;

        Vector3 prev = transform.position + leftBound * viewDistance;

        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;

            float angle = Mathf.Lerp(
                viewAngle * 0.5f,
                -viewAngle * 0.5f,
                t
            );

            Vector3 point =
                Quaternion.Euler(0, 0, angle) * forward * viewDistance
                + (Vector3)transform.position;

            Gizmos.DrawLine(prev, point);

            prev = point;
        }

        if (player != null)
        {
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

    private void OnDestroy()
    {
        if (coneMesh != null)
            Destroy(coneMesh);

        if (coneMaterial != null)
            Destroy(coneMaterial);
    }
}
