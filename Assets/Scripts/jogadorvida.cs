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

    [Header("Efeitos de Morte Dramática")]
    [Tooltip("Arraste o Particle System de explosão aqui")]
    public ParticleSystem particulasExplosao;
    [Tooltip("Arraste o AudioSource que vai tocar a explosão")]
    public AudioSource audioSourceMorte;
    [Tooltip("Coloque o seu arquivo de som .mp3/.wav de 8-bit aqui")]
    public AudioClip somExplosao8Bit;
    [Tooltip("Quantos segundos a tela vai esperar antes de dar Game Over?")]
    public float tempoParaGameOver = 1.5f;

    private bool intocavel = false;
    private SpriteRenderer meuSpriteRenderer;
    private Vector3 escalaOriginal; 

    private Collider2D meuColisor;
    private float raioOriginalColisor;
    private Vector2 tamanhoOriginalColisor;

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

        if (meuControle != null) meuControle.enabled = true;
        if (meuColisor != null) meuColisor.enabled = true;
        if (meuSpriteRenderer != null) meuSpriteRenderer.enabled = true;
    }

void OnTriggerEnter2D(Collider2D hit)
    {
        bool imunePeloDash = (meuControle != null && meuControle.isInvincible);

        if (hit.CompareTag("Inimigo") && !intocavel && !imunePeloDash)
        {
            TomarDano();
            
            if (vidaAtual > 0)
            {
                // Voltou ao normal, chamando apenas o impacto
                GetComponent<EfeitosDeImpacto>().ReceberImpacto();
            }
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
            
            // O Jogador "some" da tela (mas continua rodando os códigos)
            if (meuControle != null) meuControle.enabled = false;
            if (meuColisor != null) meuColisor.enabled = false;
            if (meuSpriteRenderer != null) meuSpriteRenderer.enabled = false;

            // Dispara as partículas nativas
            if (particulasExplosao != null) particulasExplosao.Play();

            // Toca o som de explosão de 8-bit
            if (audioSourceMorte != null && somExplosao8Bit != null)
            {
                audioSourceMorte.PlayOneShot(somExplosao8Bit);
            }

            // Inicia a contagem regressiva para a tela de derrota
            StartCoroutine(AguardarEChamarGameOver()); 
        }
        else
        {
            StartCoroutine(FicarInvulneravel());
        }
    }

    private IEnumerator AguardarEChamarGameOver()
    {
        // Deixa o jogador curtir a explosão rolando na tela
        yield return new WaitForSeconds(tempoParaGameOver);
        
        // congela tudo na tela de derrota
        TelaDeDerrota.instancia.AcionarGameOver();
    }

    private void AtualizarVisualCompleto()
    {
        if (meuSpriteRenderer == null) return;

        if (vidaAtual >= 3)
            meuSpriteRenderer.sprite = imagemVidaCompleta;
        else if (vidaAtual == 2)
            meuSpriteRenderer.sprite = imagemDanoLeve;
        else if (vidaAtual == 1)
            meuSpriteRenderer.sprite = imagemDanoCritico;

        float porcentagemVida = (float)vidaAtual / vidaMaxima;
        float fatorEncolhimento = Mathf.Max(porcentagemVida, 0.5f); 
        transform.localScale = escalaOriginal * fatorEncolhimento;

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

    public void ReviverJogador()
    {
        vidaAtual = vidaMaxima;
        intocavel = false;
        
        if (meuControle != null) meuControle.enabled = true;
        if (meuColisor != null) meuColisor.enabled = true;
        if (meuSpriteRenderer != null) meuSpriteRenderer.enabled = true;
        
        // Desliga a explosão caso tenha sobrado alguma partícula voando
        if (particulasExplosao != null) particulasExplosao.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        
        AtualizarVisualCompleto();
        AtualizarTelaUI();
    }
}