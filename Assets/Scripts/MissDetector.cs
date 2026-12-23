using UnityEngine;
using UnityEngine.Rendering;

public class MissDetector : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Ball"))
        {
            
            BallController ball = collision.GetComponent<BallController>();

            if(ball != null)
            {
                ball.ResetBall();
                gameManager.completeShot();
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
