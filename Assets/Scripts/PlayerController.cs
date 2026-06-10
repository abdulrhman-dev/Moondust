using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float thrustForce = 15f;
    public float maxSpeed = 5f;
    public GameObject flame;
    private float elapsedTime = 0f;
    private float score = 0f;
    public float scoreMultiplier = 10f;

    public UIDocument uiDocument;
    private Label scoreText;
    private Label highScoreText;
    private Button restartButton;

    public GameObject explosionEffect;

    public GameObject borders;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        flame.SetActive(false);
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        highScoreText = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");

        restartButton.style.display = DisplayStyle.None;
        highScoreText.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        UpdateScore();
    }

    void MovePlayer()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;
            rb.AddForce(direction * thrustForce);
            flame.SetActive(true);
        }
        else
        {
            flame.SetActive(false);
        }


        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = $"Score: {score}";


    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        float currHighScore = PlayerPrefs.GetFloat("highScore");
        float newHighScore = Mathf.Max(score, currHighScore);

        PlayerPrefs.SetFloat("highScore", newHighScore);

        highScoreText.style.display = DisplayStyle.Flex;
        highScoreText.text = $"High Score: {newHighScore}";

        Instantiate(explosionEffect, transform.position, transform.rotation);
        Destroy(gameObject);
        restartButton.style.display = DisplayStyle.Flex;

        borders.SetActive(false);

    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
