using UnityEngine;

public class BallController : MonoBehaviour
{
    [SerializeField] private float shotForce = 8.0f;
    [SerializeField] private GameManager gameManager;
    private Rigidbody2D rb;
    private AudioSource kickSound;
    private bool hasShot;
    private bool canShoot = true;
    private Vector3 initialPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        initialPosition = transform.position;
    

        kickSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && !hasShot && canShoot)
        {
            Shoot();
        }
        
    }

    private void Shoot()
    {
        Vector2 direction = (Camera.main.ScreenToWorldPoint(Input.mousePosition)
        - transform.position).normalized;

        rb.AddForce(direction * shotForce, ForceMode2D.Impulse);
        hasShot = true;
        kickSound.Play();
        gameManager.RegisterShot();
    }

    public void ResetBall()
    {
    
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = initialPosition;
        hasShot = false;
        rb.Sleep();

    }
    public void DisableShooting()
    {
        canShoot = false;
    }
}
