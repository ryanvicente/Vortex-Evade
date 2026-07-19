using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DoodleUI : MonoBehaviour
{
    [Header("Configurações")]
    public float forcaPulo = 800f;
    public float gravidade = 1500f;
    public float velocidadeLateral = 600f;

    [Header("Limites da Tela (Em Pixels UI)")]
    [Tooltip("Distância do centro até a borda lateral")]
    public float limiteHorizontal = 450f; 
    [Tooltip("Onde é o fundo do poço (Game Over)")]
    public float limiteFundo = -500f;

    [Header("Referências UI")]
    public RectTransform jogadorUI;
    public GameObject prefabPlataformaUI;
    public Transform containerPlataformas;

    private float velocidadeY = 0f;
    private List<RectTransform> plataformasAtivas = new List<RectTransform>();
    private float proximaAlturaY = 0f;

    void OnEnable()
    {
        // Reinicia o jogador e as variáveis
        jogadorUI.anchoredPosition = new Vector2(0, -100f); // Começa um pouco mais acima
        velocidadeY = forcaPulo;
        
        //Começa a gerar plataformas a partir de onde o jogador está
        proximaAlturaY = -200f; 

        // Limpa plataformas da rodada anterior
        foreach (var p in plataformasAtivas) {
            if (p != null) Destroy(p.gameObject);
        }
        plataformasAtivas.Clear();

        // Garante que a primeira plataforma nasce exatamente abaixo dos pés do jogador para ele não cair direto
        GameObject objInicial = Instantiate(prefabPlataformaUI, containerPlataformas);
        RectTransform rtInicial = objInicial.GetComponent<RectTransform>();
        rtInicial.anchoredPosition = new Vector2(0, -250f);
        plataformasAtivas.Add(rtInicial);

        // Cria o resto das plataformas subindo
        for (int i = 0; i < 7; i++) 
        {
            GerarPlataforma();
        }
    }
    void Update()
    {
        // Usa o unscaledDeltaTime porque o Time.timeScale do jogo principal está em 0 (Pausado)
        float dt = Time.unscaledDeltaTime;

        // Movimento Lateral
        float inputX = 0;
        if (UnityEngine.InputSystem.Keyboard.current.aKey.isPressed || UnityEngine.InputSystem.Keyboard.current.leftArrowKey.isPressed) inputX = -1;
        if (UnityEngine.InputSystem.Keyboard.current.dKey.isPressed || UnityEngine.InputSystem.Keyboard.current.rightArrowKey.isPressed) inputX = 1;

        // Física Y 
        velocidadeY -= gravidade * dt;

        Vector2 pos = jogadorUI.anchoredPosition;
        pos.x += inputX * velocidadeLateral * dt;
        pos.y += velocidadeY * dt;

        // Efeito Pac-Man nas laterais
        if (pos.x > limiteHorizontal) pos.x = -limiteHorizontal;
        else if (pos.x < -limiteHorizontal) pos.x = limiteHorizontal;

        jogadorUI.anchoredPosition = pos;

        // Efeito da Câmera
        if (pos.y > 0)
        {
            float diferenca = pos.y;
            pos.y = 0;
            jogadorUI.anchoredPosition = pos;

            proximaAlturaY -= diferenca;

            // Move as plataformas para baixo
            for (int i = plataformasAtivas.Count - 1; i >= 0; i--)
            {
                Vector2 platPos = plataformasAtivas[i].anchoredPosition;
                platPos.y -= diferenca;
                plataformasAtivas[i].anchoredPosition = platPos;

                // Se a plataforma saiu da tela por baixo, destrua e crie uma nova lá em cima
                if (platPos.y < limiteFundo - 100f) 
                {
                    Destroy(plataformasAtivas[i].gameObject);
                    plataformasAtivas.RemoveAt(i);
                    GerarPlataforma();
                }
            }
        }

        // Colisão de Mentira
        if (velocidadeY < 0) // Só pula se estiver caindo (passando por cima da plataforma)
        {
            foreach (var plat in plataformasAtivas)
            {
                // Verifica a distância entre os centros no eixo X e Y
                if (Mathf.Abs(pos.x - plat.anchoredPosition.x) < 70f && Mathf.Abs(pos.y - plat.anchoredPosition.y) < 25f)
                {
                    velocidadeY = forcaPulo;
                    break;
                }
            }
        }

        // Game Over (Se o jogador cair fora da tela)
        if (pos.y < limiteFundo)
        {
            OnEnable(); // Reinicia o minigame imediatamente
        }
    }

    void GerarPlataforma()
    {
        // Instancia a imagem da plataforma e coloca ela no lugar certo
        GameObject obj = Instantiate(prefabPlataformaUI, containerPlataformas);
        RectTransform rt = obj.GetComponent<RectTransform>();
        
        rt.anchoredPosition = new Vector2(Random.Range(-limiteHorizontal + 50f, limiteHorizontal - 50f), proximaAlturaY);
        plataformasAtivas.Add(rt);
        
        // Sobe o Y para a próxima plataforma nascer mais alta
        proximaAlturaY += Random.Range(150f, 250f); 
    }
}