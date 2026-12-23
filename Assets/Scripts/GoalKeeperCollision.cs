using UnityEngine;

public class GoalKeeperCollision : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject saveManager;
    private AudioSource catchBall;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            StartCoroutine(ShowSaveMessage());
            catchBall.Play();

            BallController ball = collision.gameObject.GetComponent<BallController>();
            if(ball != null)
            {
                ball.ResetBall();
            }
        }
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        catchBall = GetComponent<AudioSource>();
        
    }
    
    public System.Collections.IEnumerator ShowSaveMessage()
    {
        saveManager.SetActive(true);
        GameObject goal = GameObject.Find("GoalMessage");
        if(goal != null)
        {
            goal.SetActive(false);
            
        }
        RectTransform rect = saveManager.GetComponent<RectTransform>();
        rect.localScale = Vector3.zero;
        float elapsed = 0f;
        float duration = 0.4f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed/duration;
            float scale = 1f + 0.4f * Mathf.Sin(t * Mathf.PI * 2f) * (1f - t);
            rect.localScale = Vector3.one * scale * t;
            yield return null;
        }

        rect.localScale = Vector3.one;
        yield return new WaitForSeconds(1.5f);
        saveManager.SetActive(false);
    }


    // Update is called once per frame

    void Update()
    {
        
    }
}
