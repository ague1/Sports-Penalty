using Unity.VisualScripting;
using UnityEngine;

public class GoalDetector : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject goalFlash;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject goalMessage;
    private AudioSource goalSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            StartCoroutine(ShowGoalMessage());
            goalSound.Play();
            StartCoroutine(ShowGoalFlash());

            scoreManager.AddGoals();
            BallController ball = collision.GetComponent<BallController>();

            if (ball != null)
                ball.ResetBall(); 

            gameManager.completeShot();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        goalSound = GetComponent<AudioSource>();
    }

    private System.Collections.IEnumerator ShowGoalMessage()
    {
        goalMessage.SetActive(true);
        GameObject save = GameObject.Find("SaveMessage");
        if(save != null)
        {
            save.SetActive(false);
        }

        RectTransform rect = goalMessage.GetComponent<RectTransform>();
        rect.localScale = Vector3.zero;
        float elapsed = 0f;
        float duration = 0.4f;
        while(elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float scale = 1f + 0.4f * Mathf.Sin(t * Mathf.PI * 2f) * (1f - t);
            rect.localScale = Vector3.one * scale * t;
            yield return null;
        }
        rect.localScale = Vector3.one;
        yield return new WaitForSeconds(1.2f);
        goalMessage.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private System.Collections.IEnumerator ShowGoalFlash()
    {
        goalFlash.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        goalFlash.SetActive(false);
    }
}
