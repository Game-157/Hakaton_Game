using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroMove : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;

    [Header("Character Sprites")]
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector2 direction;
    private Vector2 lastDirection = Vector2.down;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Начальное направление — вниз
        UpdateSprite();
    }

    void Update()
    {
        // Считываем нажатия клавиш
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        direction = new Vector2(moveX, moveY).normalized;

        // Меняем направление спрайта только при движении
        if (direction != Vector2.zero)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                lastDirection = direction.x > 0
                    ? Vector2.right
                    : Vector2.left;
            }
            else
            {
                lastDirection = direction.y > 0
                    ? Vector2.up
                    : Vector2.down;
            }

            UpdateSprite();
        }
    }

    void FixedUpdate()
    {
        // Движение через Rigidbody2D
        rb.velocity = direction * speed;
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
}
