using UnityEngine;

public class GoalKeeperController : MonoBehaviour
{
    [SerializeField] private float limit = 1.5f;
    [SerializeField] private float speed = 2f;

    private int direction = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
        if (transform.position.x >= limit)
        {
            direction = -1;
        }
        else if (transform.position.x <= -limit)
        {
            direction = 1;
        }
    }
}
