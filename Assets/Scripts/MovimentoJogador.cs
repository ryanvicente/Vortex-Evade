using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Visual do Dash")]
    public TrailRenderer dashTrail;

    [Header("Configurações de Movimento")]
    public float moveSpeed = 10f;
    
    // --- VARIÁVEIS DE PESO E INÉRCIA ---
    [Tooltip("Quão rápido ele atinge a velocidade máxima")]
    public float aceleracao = 15f; 
    [Tooltip("Quão longe ele escorrega ao soltar o botão (Menor = mais escorregadio)")]
    public float desaceleracao = 8f; 
    
    private Vector2 movementInput;
    private Rigidbody2D rb;

    [Header("Configurações de Dash")]
    public float dashSpeed = 30f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.2f;
    private bool isDashing = false;
    private bool canDash = true;
    
    [HideInInspector]
    public bool isInvincible = false; 

    [Header("Efeitos Visuais (Deformação)")]
    public float walkStretchFactor = 1.2f;
    public float dashStretchFactor = 1.8f;
    public float deformationLerpSpeed = 15f;
    
    private Vector3 originalScale;
    private Transform visualChild;

    private InputAction moveAction;
    private InputAction dashAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;

        visualChild = transform.Find("Visual"); 
        if (visualChild == null) visualChild = transform;

        // Garante que o rastro comece desligado
        if (dashTrail != null) dashTrail.emitting = false;

        isInvincible = false; 

        moveAction = new InputAction("Move");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        dashAction = new InputAction("Dash", binding: "<Keyboard>/space");
    }

    void OnEnable() 
    { 
        moveAction.Enable(); 
        dashAction.Enable(); 
        isDashing = false;
        canDash = true;
        isInvincible = false;
        movementInput = Vector2.zero;

        if (rb != null) rb.linearVelocity = Vector2.zero;

        if (visualChild != null && originalScale != Vector3.zero)
        {
            visualChild.localScale = originalScale;
            visualChild.localRotation = Quaternion.identity;
        }

        // Limpa o rastro ao ativar
        if (dashTrail != null)
        {
            dashTrail.Clear();
            dashTrail.emitting = false;
        }
    }

    void OnDisable() 
    { 
        moveAction.Disable(); 
        dashAction.Disable(); 
    }

    void Update()
    {
        if (isDashing) return;
        movementInput = moveAction.ReadValue<Vector2>().normalized;

        if (dashAction.WasPressedThisFrame() && canDash && movementInput != Vector2.zero)
        {
            StartCoroutine(DashRoutine());
        }
        
        float limiteX = 8.5f; 
        float limiteY = 4.8f; 
        Vector3 posicaoAtual = transform.position;
        posicaoAtual.x = Mathf.Clamp(posicaoAtual.x, -limiteX, limiteX);
        posicaoAtual.y = Mathf.Clamp(posicaoAtual.y, -limiteY, limiteY);
        transform.position = posicaoAtual;
    }

    void FixedUpdate()
    {
        if (!isDashing)
        {
            Vector2 targetVelocity = movementInput * moveSpeed;
            float taxaDeMudanca = (movementInput.magnitude > 0) ? aceleracao : desaceleracao;
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetVelocity, Time.fixedDeltaTime * taxaDeMudanca);
        }
        AnimateVfx();
    }

    private void AnimateVfx()
    {
        Vector2 velocity = rb.linearVelocity;
        float currentSpeed = velocity.magnitude;

        if (currentSpeed < 0.1f)
        {
            visualChild.localScale = Vector3.Lerp(visualChild.localScale, originalScale, Time.deltaTime * deformationLerpSpeed);
            visualChild.localRotation = Quaternion.Lerp(visualChild.localRotation, Quaternion.identity, Time.deltaTime * deformationLerpSpeed);
            return;
        }

        float targetStretch = isDashing ? dashStretchFactor : walkStretchFactor;
        float currentMaxSpeed = isDashing ? dashSpeed : moveSpeed;
        float speedPercent = currentSpeed / currentMaxSpeed;
        float stretchEffect = Mathf.Lerp(1f, targetStretch, speedPercent);
        float squashEffect = 1f / stretchEffect;

        Vector3 targetScaleVector = new Vector3(originalScale.x * stretchEffect, originalScale.y * squashEffect, originalScale.z);
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        visualChild.localScale = Vector3.Lerp(visualChild.localScale, targetScaleVector, Time.deltaTime * deformationLerpSpeed);
        visualChild.localRotation = Quaternion.Lerp(visualChild.localRotation, targetRotation, Time.deltaTime * deformationLerpSpeed);
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;
        isInvincible = true;

        // --- LIGA APENAS O TRAIL RENDERER ---
        if (dashTrail != null)
        {
            dashTrail.Clear();
            dashTrail.emitting = true;
        }

        rb.linearVelocity = movementInput * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        // --- DESLIGA O TRAIL RENDERER ---
        if (dashTrail != null)
        {
            dashTrail.emitting = false;
        }

        isDashing = false;
        isInvincible = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}