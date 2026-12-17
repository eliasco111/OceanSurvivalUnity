/// <summary>
/// Moves objects horizontally and destroys when off-screen.
/// </summary>
public class ObjectMover : MonoBehaviour
{
    /// <summary>
    /// Called every frame. Moves object horizontally and destroys when off-screen.
    /// </summary>
    private void Update()
    {
        // Move horizontally using Tuning.objectMoveSpeed * Time.deltaTime
        float moveX = Tuning.objectMoveSpeed * Time.deltaTime;

        // Move object (assumes movement along X-axis)
        transform.position += new Vector3(moveX, 0, 0) * Time.deltaTime;

        // Destroy object once it crosses the opposite boundary
        // If |x| > spawnXMargin + 2.0f, destroy the object
        if (Mathf.Abs(transform.position.x) > Tuning.spawnXMargin + 2.0f)
        {
            Destroy(gameObject);
        }
    }
}