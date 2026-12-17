using UnityEngine;

/// <summary>
/// Player controller with 4-direction movement, sprite flipping, and screen boundary clamping.
/// All speed and boundary values reference Tuning.cs constants.
/// </summary>
public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// Reference to the SpriteRenderer component for flipX control.
    /// </summary>
    private SpriteRenderer spriteRenderer;

    /// <summary>
    /// Called before the first frame update. Caches the SpriteRenderer reference.
    /// </summary>
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Called every frame. Handles input, movement, flipping, and clamping.
    /// </summary>
    private void Update()
    {
        // Read horizontal and vertical input (Arrow keys and WASD)
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        // Move using delta-time scaling and Tuning speed constant
        Vector3 newPosition = transform.position + new Vector3(moveX, moveY, 0) * Tuning.playerMoveSpeed * Time.deltaTime;

        // Clamp position within screen boundaries from Tuning.cs
        newPosition.x = Mathf.Clamp(newPosition.x, Tuning.minX, Tuning.maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, Tuning.minY, Tuning.maxY);

        transform.position = newPosition;

        // Flip sprite based on horizontal movement direction
        if (moveX < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveX > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}