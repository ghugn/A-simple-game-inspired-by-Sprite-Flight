// FILE: PlayerController.cs
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float thrustForce = 10f;
    public GameObject boosterFlame;
    
    [Header("Boost Settings")]
    public float boostForce = 15f; 
    public float boostCooldown = 3f;
    public GameObject boostEffect;
    
    [Header("Game Effects")]
    public GameObject explosionEffect;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private bool canBoost = true;
    private Vector2 moveDirection;
    private bool isThrusting = false;
    private bool boostTriggered = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        isThrusting = Mouse.current.leftButton.isPressed;
        if (isThrusting)
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Mouse.current.position.value);
            moveDirection = ((Vector2)mousePos - rb.position).normalized;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame) { boosterFlame?.SetActive(true); }
        else if (Mouse.current.leftButton.wasReleasedThisFrame) { boosterFlame?.SetActive(false); }

        if (Keyboard.current.xKey.wasPressedThisFrame && canBoost) { boostTriggered = true; }
    }
    
    void FixedUpdate()
    {
        if (isThrusting)
        {
            transform.up = moveDirection; 
            rb.AddForce(transform.up * thrustForce);
        }

        if (boostTriggered)
        {
            TriggerBoost();
            boostTriggered = false;
        }
    }

    void TriggerBoost()
    {
        AudioManager.Instance.PlaySFX("PlayerBoost");
        rb.AddForce(transform.up * boostForce, ForceMode2D.Impulse);
        StartCoroutine(BoostCooldown());
        
        if (boostEffect != null) { Instantiate(boostEffect, transform.position, transform.rotation); }
    }

    IEnumerator BoostCooldown()
    {
        canBoost = false;
        yield return new WaitForSeconds(boostCooldown);
        canBoost = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("Wall"))
        {
            // PHÁT ÂM THANH NỔ NGAY LẬP TỨC
            AudioManager.Instance.PlaySFX("Explosion"); 
            
            if (explosionEffect != null) { Instantiate(explosionEffect, transform.position, Quaternion.identity); }
            
            GameManager.instance.GameOver();
            Destroy(gameObject);
        }
    }
}