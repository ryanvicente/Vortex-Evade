using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class MinijogoLoading : MonoBehaviour
{
    [Header("Elementos da UI")]
    public RectTransform jogadorUI;
    public RectTransform plataformaUI;
    public TextMeshProUGUI textoPontuacao;

    [Header("Física (Estilo Doodle Jump)")]
    public float forcaPulo = 600f;
    public float gravidade = -1200f;
    public float velocidadeQuedaCena = 250f;

    private float velocidadeY = 0f;
    private int pontuacao = 0;
    private float limiteInferiorTela = -400f;
    private float limiteSuperiorTela = 400f;

    void Start()
    {
        ResetarMinijogo();
    }

    void Update()
    {
        if (jogadorUI == null || plataformaUI == null) return;

        // MOVIMENTAÇÃO VERTICAL DO JOGADOR
        velocidadeY += gravidade * Time.unscaledDeltaTime;
        Vector2 posJogador = jogadorUI.anchoredPosition;
        posJogador.y += velocidadeY * Time.unscaledDeltaTime;
        jogadorUI.anchoredPosition = posJogador;

        // MOVIMENTAÇÃO DA PLATAFORMA 
        Vector2 posPlataforma = plataformaUI.anchoredPosition;
        
        if (velocidadeY > 0)
        {
            posPlataforma.y -= velocidadeY * Time.unscaledDeltaTime;
        }
        else
        {
            // Movimento sutil constante para baixo para manter o desafio ativo
            posPlataforma.y -= velocidadeQuedaCena * Time.unscaledDeltaTime;
        }

        // Se a plataforma sumir pela parte de baixo da tela, ela reseta no topo com um X aleatório
        if (posPlataforma.y < limiteInferiorTela)
        {
            posPlataforma.y = limiteSuperiorTela;
            posPlataforma.x = Random.Range(-300f, 300f); // Sorteia uma nova posição horizontal
            
            pontuacao++;
            if (textoPontuacao) textoPontuacao.text = "Score: " + pontuacao;
            
            // Aumenta a velocidade de queda do cenário sutilmente para aumentar a dificuldade
            velocidadeQuedaCena += 15f; 
        }
        plataformaUI.anchoredPosition = posPlataforma;

        // CHECAGEM DE COLISÃO
        if (velocidadeY < 0)
        {
            if (ChecarColisaoPlataforma())
            {
                velocidadeY = forcaPulo; // Dá o impulso do pulo automático!
            }
        }

        // GAME OVER DO MINIJOGO
        if (jogadorUI.anchoredPosition.y < limiteInferiorTela - 100f)
        {
            ResetarMinijogo();
        }
    }

    private bool ChecarColisaoPlataforma()
    {
        // Distância horizontal entre o jogador e a plataforma
        float distAxeX = Mathf.Abs(jogadorUI.anchoredPosition.x - plataformaUI.anchoredPosition.x);
        
        // Distância vertical entre o jogador e a plataforma
        float distAxeY = jogadorUI.anchoredPosition.y - plataformaUI.anchoredPosition.y;

        // Ajustar esses valores baseados no tamanho visual das imagens no Canvas:
        // distAxeX < 70f significa que o jogador está pisando dentro da largura da plataforma
        // distAxeY de 0f a 30f indica que o jogador cruzou a linha de "teto" da plataforma vindo de cima
        if (distAxeX < 70f && distAxeY > 0f && distAxeY < 30f)
        {
            return true;
        }

        return false;
    }

    private void ResetarMinijogo()
    {
        pontuacao = 0;
        velocidadeQuedaCena = 250f;
        velocidadeY = forcaPulo; // Começa o jogo já pulando
        
        if (textoPontuacao) textoPontuacao.text = "Score: " + pontuacao;

        // Centraliza o jogador
        if (jogadorUI != null) jogadorUI.anchoredPosition = new Vector2(0f, -100f);

        // Posiciona a primeira plataforma logo abaixo do jogador para o quique inicial
        if (plataformaUI != null) plataformaUI.anchoredPosition = new Vector2(0f, -200f);
    }
}