using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float speed = 5f;
    private float leftEdge;

    private float currentSpeed;

    private void Start()
    {
        if (Camera.main != null)
        {
            leftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
        }
        else
        {
            leftEdge = -15f; // Fallback value
        }

        // Adjust speed dynamically based on current score
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            // Increase speed by 0.25f for every point scored, up to a maximum speed increase of 4f
            currentSpeed = speed + Mathf.Min(gm.GetScore() * 0.25f, 4f);
        }
        else
        {
            currentSpeed = speed;
        }
    }
    private void Update()
    {
        transform.position += Vector3.left * currentSpeed * Time.deltaTime;
        if(transform.position.x<leftEdge)
        {
            Destroy(gameObject);
        }
    }
}
