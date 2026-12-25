using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float padding = 0.5f;

    private Rigidbody2D rb;
    private PlayerInput playerInput;

    private Camera mainCamera;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        mainCamera = Camera.main;
        CalculateBounds();
    }

    private void CalculateBounds()
    {
        minBounds = mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
    }

    private void FixedUpdate()
    {
        Vector2 targetPos = rb.position + playerInput.MoveDirection * (moveSpeed * Time.fixedDeltaTime);
        targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x + padding, maxBounds.x - padding);
        targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y + padding, maxBounds.y - padding);
        rb.MovePosition(targetPos);
    }
}
