using UnityEngine;
using UnityEngine.UI; 
using System.Collections;

public class JogadorVida : MonoBehaviour
{
    [Header("Status de Saúde")]
    public int vidaMaxima = 3;
    public int vidaAtual;
    public float tempoInvulnerabilidade = 1.5f;

    [Header("Imagens (Sprites) do Dano")]
    public Sprite imagemVidaCompleta; 
    public Sprite imagemDanoLeve;     
    public Sprite imagemDanoCritico;   

    [Header("A Tela do Jogo (UI)")]
    public Text textoDeVida; 

    private bool intocavel = false;
    private SpriteRenderer meuSpriteRenderer;
    private Vector3 escalaOriginal; 

    // Variáveis para salvar a Hitbox original
    private Collider2D meuColisor;
    private float raioOriginalColisor;
    private Vector2 tamanhoOriginalColisor;

    // A CONEXÃO COM O SCRIPT DE MOVIMENTO!
    private PlayerController meuControle;

    void Start()
    {
        vidaAtual = vidaMaxima;
        meuControle = GetComponent<PlayerController>();

        meuSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        escalaOriginal = transform.localScale; 
        
        meuColisor = GetComponent<Collider2D>();
        if (meuColisor is CircleCollider2D circulo)
            raioOriginalColisor = circulo.radius;
        else if (meuColisor is BoxCollider2D caixa)
            tamanhoOriginalColisor = caixa.size;

        AtualizarVisualCompleto(); 
        AtualizarTelaUI(); 
    }

    void OnTriggerEnter2D(Collider2D hit)
    {
        // Lê a variável "isInvincible" do script PlayerController
        bool imunePeloDash = (meuControle != null && meuControle.isInvincible);

        // Se bater no inimigo, NÃO tiver tomado dano recente e NÃO estiver no meio do Dash...
        if (hit.CompareTag("Inimigo") && !intocavel && !imunePeloDash)
        {
            TomarDano();
        }
    }

public void TomarDano()
    {
        vidaAtual--;
        AtualizarTelaUI(); 
        AtualizarVisualCompleto(); 

        if (vidaAtual <= 0)
        {
            if (textoDeVida != null) textoDeVida.text = "VOCÊ FOI DESTRUÍDO!";
            
            TelaDeDerrota.instancia.AcionarGameOver(); 
            
            gameObject.SetActive(false); 
        }
        else
        {
            StartCoroutine(FicarInvulneravel());
        }
    }

    private void AtualizarVisualCompleto()
    {
        if (meuSpriteRenderer == null) return;

        // TROCA DE IMAGEM
        if (vidaAtual >= 3)
            meuSpriteRenderer.sprite = imagemVidaCompleta;
        else if (vidaAtual == 2)
            meuSpriteRenderer.sprite = imagemDanoLeve;
        else if (vidaAtual == 1)
            meuSpriteRenderer.sprite = imagemDanoCritico;

        // ENCOLHIMENTO VISUAL
        float porcentagemVida = (float)vidaAtual / vidaMaxima;
        float fatorEncolhimento = Mathf.Max(porcentagemVida, 0.5f); 
        transform.localScale = escalaOriginal * fatorEncolhimento;

        // COMPENSAÇÃO DA HITBOX
        if (meuColisor != null)
        {
            if (meuColisor is CircleCollider2D circulo)
                circulo.radius = raioOriginalColisor / fatorEncolhimento;
            else if (meuColisor is BoxCollider2D caixa)
                caixa.size = tamanhoOriginalColisor / fatorEncolhimento;
        }
    }

    private void AtualizarTelaUI()
    {
        if (textoDeVida != null) textoDeVida.text = "VIDA: " + vidaAtual;
    }

    private IEnumerator FicarInvulneravel()
    {
        intocavel = true;
        float tempoPassado = 0f;
        while (tempoPassado < tempoInvulnerabilidade)
        {
            if (meuSpriteRenderer != null) 
                meuSpriteRenderer.enabled = !meuSpriteRenderer.enabled;
                
            yield return new WaitForSeconds(0.1f);
            tempoPassado += 0.1f;
        }
        
        if (meuSpriteRenderer != null) 
            meuSpriteRenderer.enabled = true;
            
        intocavel = false;
    }
}