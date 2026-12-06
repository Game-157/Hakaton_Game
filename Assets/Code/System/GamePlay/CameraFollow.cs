using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Цель")]
    [SerializeField] private Transform target;

    [Header("Настройки камеры")]
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Границы уровня")]
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Плавное движение за игроком
        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        Vector3 smoothedPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        // Размер видимой области камеры
        float cameraHeight = cam.orthographicSize;
        float cameraWidth = cameraHeight * cam.aspect;

        // Ограничение камеры границами уровня
        float minX = minBounds.x + cameraWidth;
        float maxX = maxBounds.x - cameraWidth;
        float minY = minBounds.y + cameraHeight;
        float maxY = maxBounds.y - cameraHeight;

        // Если уровень меньше камеры, ставим камеру в центр
        float clampedX = minX > maxX
            ? (minBounds.x + maxBounds.x) / 2f
            : Mathf.Clamp(smoothedPosition.x, minX, maxX);

        float clampedY = minY > maxY
            ? (minBounds.y + maxBounds.y) / 2f
            : Mathf.Clamp(smoothedPosition.y, minY, maxY);

        transform.position = new Vector3(
            clampedX,
            clampedY,
            transform.position.z
        );
    }
}
