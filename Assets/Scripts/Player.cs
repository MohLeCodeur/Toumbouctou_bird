using UnityEngine;
using UnityEngine.UIElements;
public class Player : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public Sprite[] sprites;
    private int spriteIndex;


    private Vector3 direction;
    public float gravity = -9.8f;
    public float strength = 5f;


    private AudioSource jumpSource;
    private AudioClip jumpSound;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Add AudioSource dynamically for SFX
        jumpSource = gameObject.AddComponent<AudioSource>();
        jumpSource.loop = false;
        jumpSource.playOnAwake = false;
        
        // Load jump sound dynamically from Assets/Resources/Audio/jump
        jumpSound = Resources.Load<AudioClip>("Audio/jump");
    }

    private void OnEnable()
    {
        transform.position = Vector3.zero;
        direction = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            direction = Vector3.up*strength;
            PlayJumpSound();
        }
        if(Input.touchCount>0)
        {
            Touch touch = Input.GetTouch(0);
            if(touch.phase == TouchPhase.Began) 
            {
                direction = Vector3.up * strength;
                PlayJumpSound();
            }
        }


        direction.y += gravity * Time.deltaTime;
        transform.position += direction *Time.deltaTime;

        // Clamp player within vertical screen bounds
        if (transform.position.y < -3.2f)
        {
            Vector3 pos = transform.position;
            pos.y = -3.2f;
            transform.position = pos;
            direction = Vector3.zero;
            
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
        else if (transform.position.y > 5.5f)
        {
            Vector3 pos = transform.position;
            pos.y = 5.5f;
            transform.position = pos;
            direction = Vector3.zero;
        }

        // Smooth rotation tilt based on vertical speed
        float targetAngle = Mathf.Clamp(direction.y * 15f, -90f, 30f);
        float lerpedAngle = Mathf.LerpAngle(transform.rotation.eulerAngles.z, targetAngle, 12f * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, lerpedAngle);
    }
    private void AnimateSprite()
    {
        spriteIndex++;
        if(spriteIndex>=sprites.Length)
        {
            spriteIndex = 0;
        }
        spriteRenderer.sprite=sprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
        {
            if (other.gameObject.CompareTag("Obstacle"))
            {
                gameManager.GameOver();
            }
            else if (other.gameObject.CompareTag("Scoring"))
            {
                gameManager.IncreaseScore();
            }
        }
    }

    private void PlayJumpSound()
    {
        if (jumpSource != null && jumpSound != null)
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                jumpSource.volume = gm.GetSfxVolume();
            }
            jumpSource.PlayOneShot(jumpSound);
        }
    }
}
