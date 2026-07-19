using UnityEngine;
using System.Collections;
using TMPro;
using System.Collections.Generic;

public class DiretorAutomatico : MonoBehaviour
{
    [Header("Coreografia")]
    public AudioSource musica;

    [Header("Telas e Menus")]
    [Tooltip("O seu menu inicial de Escolher Música ou Voltar (Crie um objeto vazio e coloque os botões dentro!)")]
    public GameObject painelSelecaoMusica; 
    [Tooltip("Arraste a sua tela preta de Carregamento aqui")]
    public GameObject painelDeCarregamento;
    [Tooltip("Arraste a sua tela de Fim de Jogo aqui")]
    public GameObject painelGameOver;

    [Header("Controle do Gerenciador Base")]
    public GerenciadorFase gerenciadorOriginal;
    private bool aguardandoLargada = false;

    [Header("Conexão com o Jogador")]
    public GameObject jogadorPrincipal;
    public JogadorVida statusDoJogador; 
    
    [Header("Interface (UI)")]
    public TextMeshProUGUI textoTempoMusica;

    [Header("Arsenal de Prefabs (Base)")]
    public GameObject prefabQuadrado;
    public GameObject prefabCirculo;
    public GameObject prefabTriangulo; 
    public GameObject prefabLaser;     

    [Header("Dificuldade")]
    public float multiplicadorDeTamanho = 0.6f;
    private float multiplicadorDeDificuldade = 1f;

    private List<GeradorFaseIA.Ataque> ataquesAgendados = new List<GeradorFaseIA.Ataque>();
    private bool faseAtiva = false;
    private int indiceAtual = 0; 
    private bool musicaPausadaPeloSistema = false;

    void Awake()
    {
        // Acha o Gerenciador na cena automaticamente
        if (gerenciadorOriginal == null) 
            gerenciadorOriginal = GetComponent<GerenciadorFase>();

        // Desliga o Gerenciador no milissegundo 0
        if (gerenciadorOriginal != null)
        {
            gerenciadorOriginal.enabled = false;
            
            if (gerenciadorOriginal.telaInicio != null) 
                gerenciadorOriginal.telaInicio.SetActive(false); 
        }
    }

void Start()
    {
        // Só o Menu de Seleção de música (Carregar/Voltar) fica visível
        if (painelSelecaoMusica != null) painelSelecaoMusica.SetActive(true);
        
        // Esconde a tela preta de IA carregando
        if (painelDeCarregamento != null) painelDeCarregamento.SetActive(false);


        // ESCONDE O JOGADOR NO MENU INICIAL!
        if (jogadorPrincipal != null) 
        {
            jogadorPrincipal.SetActive(false);
        }
    }

    public void DefinirEExecutarFase(GeradorFaseIA.Ataque[] novosAtaques)
    {
        ataquesAgendados.Clear();
        ataquesAgendados.AddRange(novosAtaques);
        ataquesAgendados.Sort((a, b) => a.tempo.CompareTo(b.tempo));

        faseAtiva = true;
        indiceAtual = 0;
        
        // A IA terminou de pensar! Esconde a tela de carregamento...
        if (painelDeCarregamento != null) painelDeCarregamento.SetActive(false);
        
        if (jogadorPrincipal != null) 
        {
            jogadorPrincipal.SetActive(true);
            jogadorPrincipal.transform.position = Vector2.zero; 
        }

        if (musica != null)
        {
            musica.Stop();
            AudioLowPassFilter filtro = musica.GetComponent<AudioLowPassFilter>();
            if (filtro != null) filtro.enabled = false;
            AudioListener.volume = 1f; 
            
            musica.time = 0f; 
        }

        // A fase está pronta. Religamos o Gerenciador Original
        if (gerenciadorOriginal != null)
        {
            gerenciadorOriginal.enabled = true; 
        }

        // Avisa o nosso próprio Update que estamos só esperando o jogador apertar a tecla
        aguardandoLargada = true;
        Debug.Log($"<color=cyan>Diretor Automático: IA pronta! Passando o bastão pro Gerenciador.</color>");
    }

void Update()
    {
        // Se a IA ainda está carregando a música, não faz NADA
        if (!faseAtiva) return;

        // Aguarda o jogador dar a largada inicial
        if (aguardandoLargada)
        {
            if (UnityEngine.InputSystem.Keyboard.current.anyKey.wasPressedThisFrame)
            {
                aguardandoLargada = false;
                if (musica != null) musica.Play();
            }
            return;
        }

        // ==========================================
        // 3. DETECTOR DE PAUSE INDEPENDENTE
        // ==========================================
        if (Time.timeScale <= 0f)
        {
            if (musica != null && musica.isPlaying)
            {
                musica.Pause();
                musicaPausadaPeloSistema = true;
            }
            return; // Bloqueia tudo enquanto estiver pausado
        }
        else if (musicaPausadaPeloSistema) 
        {
            if (musica != null) musica.UnPause();
            musicaPausadaPeloSistema = false;
        }


        // GATILHO DE VITÓRIA
        if (musica != null && !musica.isPlaying)
        {
            faseAtiva = false; // Trava a IA
            
            if (gerenciadorOriginal != null)
            {
                gerenciadorOriginal.DeclararVitoria();
            }
            return; // Encerra o Update para não tentar atirar mais nada
        }


        // ROTINA NORMAL DE GAMEPLAY

        if (textoTempoMusica != null)
        {
            textoTempoMusica.text = "Tempo: " + musica.time.ToString("0.00") + "s";
        }

        CalcularDificuldadeDinamica();

        // O Spawn de Ataques (Anti-Buffer continua aqui)
        while (indiceAtual < ataquesAgendados.Count && musica.time >= ataquesAgendados[indiceAtual].tempo)
        {
            float atrasoDoAtaque = musica.time - ataquesAgendados[indiceAtual].tempo;

            if (atrasoDoAtaque < 1.0f)
            {
                LancarDesafioUnico(ataquesAgendados[indiceAtual].idAtaque);
            }

            indiceAtual++; 
        }
    }


    public void ReiniciarFaseAtual()
    {
        if (ataquesAgendados == null || ataquesAgendados.Count == 0) return;
        Debug.Log("<color=green>Reiniciando a fase com a mesma coreografia da IA!</color>");

        //Destrói todos os obstáculos e lasers
        ObstaculoAvancado[] obstaculosAntigos = FindObjectsByType<ObstaculoAvancado>(FindObjectsSortMode.None);
        foreach (ObstaculoAvancado obs in obstaculosAntigos)
        {
            if (obs != null) Destroy(obs.gameObject);
        }

        //Revive e reposiciona o jogador
        if (jogadorPrincipal != null)
        {
            jogadorPrincipal.SetActive(true);
            jogadorPrincipal.transform.position = Vector2.zero;
        }

        if (statusDoJogador != null)
        {
            statusDoJogador.vidaAtual = statusDoJogador.vidaMaxima;
        }

        //Zera o cronômetro do Diretor
        indiceAtual = 0;
        faseAtiva = true;

        //Reinicia a música e garante que o som está limpo
        if (musica != null)
        {
            musica.Stop();
            
            AudioLowPassFilter filtro = musica.GetComponent<AudioLowPassFilter>();
            if (filtro != null) filtro.enabled = false;
            
            AudioListener.volume = 1f; 
            musica.Play();
        }
    }

    

    private void CalcularDificuldadeDinamica()
    {
        if (statusDoJogador == null) return;

        float progressoMusica = musica.time / musica.clip.length; 
        float saudeJogador = (float)statusDoJogador.vidaAtual / statusDoJogador.vidaMaxima;

        if (saudeJogador <= 0.35f && progressoMusica < 0.8f)
            multiplicadorDeDificuldade = 0.6f; 
        else if (saudeJogador == 1f)
            multiplicadorDeDificuldade = 1.1f;
        else
            multiplicadorDeDificuldade = 0.85f; 
    }

    private void LancarDesafioUnico(int index)
    {
        Debug.Log($"<color=orange>[SPAWN]</color> Lançando Padrão [{index}] no tempo {musica.time:F2}s");

        switch (index)
        {
            case 0: StartCoroutine(Desafio_ExplosaoDeCirculos()); break;
            case 1: StartCoroutine(Desafio_ChuvaDeMeteoros()); break;
            case 2: StartCoroutine(Desafio_EsmagadorDuplo()); break;
            case 3: StartCoroutine(Desafio_LaserOrbital()); break;
            case 4: StartCoroutine(Desafio_BumeranguesLaterais()); break;
            case 5: StartCoroutine(Desafio_LaserEmCruz()); break; 
            case 6: StartCoroutine(Desafio_LabirintoRitmico()); break; 
            case 7: StartCoroutine(Desafio_GradeDeLasers()); break;
            case 8: StartCoroutine(Desafio_OndaSenoidal()); break;
            case 9: StartCoroutine(Desafio_PrisaoQuadrada()); break;
            case 10: StartCoroutine(Desafio_EsmagadorVertical()); break;
            case 11: StartCoroutine(Desafio_ExplosaoEmCadeia()); break;
            case 12: StartCoroutine(Desafio_MetralhadoraEsquerda()); break;
            case 13: StartCoroutine(Desafio_MetralhadoraDireita()); break;
            case 14: StartCoroutine(Desafio_BumeranguesVerticais()); break;
            case 15: StartCoroutine(Desafio_ZigueZagueDuplo()); break;
            case 16: StartCoroutine(Desafio_InvasaoDeCirculos()); break;
            case 17: StartCoroutine(Desafio_CorredorApertado()); break;
            case 18: StartCoroutine(Desafio_ChuvaDiagonal()); break;
            case 19: StartCoroutine(Desafio_Tsunami()); break;
            case 20: StartCoroutine(Desafio_PulsarMortal()); break;
            case 21: StartCoroutine(Desafio_CercoDeLasers()); break;
            case 22: StartCoroutine(Desafio_TrioDeMeteoros()); break;
            case 23: StartCoroutine(Desafio_VassouraDeLasers()); break;
            case 24: StartCoroutine(Desafio_CaosTotal()); break;
            case 25: StartCoroutine(Desafio_ParedeComBuracoVertical()); break;
            case 26: StartCoroutine(Desafio_ParedeComBuracoHorizontal()); break;
            case 27: StartCoroutine(Desafio_EmboscadaTriangular()); break;
            case 28: StartCoroutine(Desafio_LasersGemeosH()); break;
            case 29: StartCoroutine(Desafio_LasersGemeosV()); break;
            case 30: StartCoroutine(Desafio_CampoMinadoDenso()); break;
            case 31: StartCoroutine(Desafio_OndasCruzadas()); break;
            case 32: StartCoroutine(Desafio_VentoForteEsquerda()); break;
            case 33: StartCoroutine(Desafio_VentoForteDireita()); break;
            case 34: StartCoroutine(Desafio_PisadasDeGigante()); break;
            case 35: StartCoroutine(Desafio_LaserPulsante()); break;
            case 36: StartCoroutine(Desafio_CirculoFechando()); break;
            case 37: StartCoroutine(Desafio_CruzInvertida()); break;
            case 38: StartCoroutine(Desafio_BumerangueAssassino()); break;
            case 39: StartCoroutine(Desafio_LabirintoVertical()); break;
            case 40: StartCoroutine(Desafio_LaserVarredorBaixoCima()); break;
            case 41: StartCoroutine(Desafio_LaserVarredorCimaBaixo()); break;
            case 42: StartCoroutine(Desafio_ParedaoEsquerdo()); break;
            case 43: StartCoroutine(Desafio_ParedaoDireito()); break;
            case 44: StartCoroutine(Desafio_TsunamiTriplo()); break;
            case 45: StartCoroutine(Desafio_ChuvaEstelar()); break;
            case 46: StartCoroutine(Desafio_GaiolaRotativa()); break;
            case 47: StartCoroutine(Desafio_TiroAoAlvo()); break;
            case 48: StartCoroutine(Desafio_XadrezMortal()); break;
            case 49: StartCoroutine(Desafio_InfernoFinal()); break;
        }
    }

    // ==========================================
    // PADRÕES DE ATAQUES
    // ==========================================

    private IEnumerator Desafio_ExplosaoDeCirculos()
    {
        int quantidade = Random.Range(4, 7);
        Vector2[] posicoes = new Vector2[quantidade];
        for (int i = 0; i < quantidade; i++) {
            posicoes[i] = new Vector2(Random.Range(-7f, 7f), Random.Range(-4f, 4f));
            CriarObstaculo(prefabCirculo, posicoes[i], ObstaculoAvancado.TipoMovimento.Inchar, Vector2.zero, 8f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        }
        yield return new WaitForSeconds(1f); 
        for (int i = 0; i < quantidade; i++) {
            CriarObstaculo(prefabCirculo, posicoes[i], ObstaculoAvancado.TipoMovimento.Inchar, Vector2.zero, 12f, 0.4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false, 2f);
        }
    }

    private IEnumerator Desafio_ChuvaDeMeteoros()
    {
        float posX = Random.Range(-7f, 7f);
        CriarObstaculo(prefabTriangulo, new Vector2(posX, 5f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.down, 12f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 3f, true);
        yield return new WaitForSeconds(1f);
        CriarObstaculo(prefabTriangulo, new Vector2(posX, 6f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.down, 12f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
    }

    private IEnumerator Desafio_EsmagadorDuplo()
    {
        GameObject avisoEsq = CriarObstaculo(prefabQuadrado, new Vector2(-10f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 6f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        GameObject avisoDir = CriarObstaculo(prefabQuadrado, new Vector2(10f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        if (avisoEsq != null) avisoEsq.transform.localScale = new Vector3(2f, 12f, 1f);
        if (avisoDir != null) avisoDir.transform.localScale = new Vector3(2f, 12f, 1f);
        yield return new WaitForSeconds(1f);
        GameObject paredeEsq = CriarObstaculo(prefabQuadrado, new Vector2(-10f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 6f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        GameObject paredeDir = CriarObstaculo(prefabQuadrado, new Vector2(10f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if (paredeEsq != null) paredeEsq.transform.localScale = new Vector3(2f, 12f, 1f);
        if (paredeDir != null) paredeDir.transform.localScale = new Vector3(2f, 12f, 1f);
    }

    private IEnumerator Desafio_LaserOrbital()
    {
        Transform jogador = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (jogador != null && prefabLaser != null) {
            float alturaAlvo = jogador.position.y;
            GameObject avisoLaser = CriarObstaculo(prefabLaser, new Vector2(0, alturaAlvo), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.EsticarHorizontal, 0f, true);
            if (avisoLaser != null) avisoLaser.transform.localScale = new Vector3(25f, 0.15f, 1f);
            yield return new WaitForSeconds(0.9f);
            GameObject ataqueLaser = CriarObstaculo(prefabLaser, new Vector2(0, alturaAlvo), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            if (ataqueLaser != null) ataqueLaser.transform.localScale = new Vector3(25f, 1.5f, 1f);
        }
    }

    private IEnumerator Desafio_BumeranguesLaterais()
    {
        CriarObstaculo(prefabTriangulo, new Vector2(-10f, 2f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.right, 6f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 4f, true);
        CriarObstaculo(prefabTriangulo, new Vector2(10f, -2f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.left, 6f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 4f, true);
        yield return new WaitForSeconds(0.9f);
        CriarObstaculo(prefabTriangulo, new Vector2(-10f, 2f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.right, 6f, 3f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 4f, false);
        CriarObstaculo(prefabTriangulo, new Vector2(10f, -2f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.left, 6f, 3f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 4f, false);
    }

    private IEnumerator Desafio_LaserEmCruz()
    {
        Transform jogador = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (jogador != null && prefabLaser != null) {
            Vector2 pontoAlvo = jogador.position;
            GameObject avisoH = CriarObstaculo(prefabLaser, new Vector2(0, pontoAlvo.y), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.EsticarHorizontal, 0f, true);
            GameObject avisoV = CriarObstaculo(prefabLaser, new Vector2(pontoAlvo.x, 0), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.EsticarVertical, 0f, true);
            if (avisoH != null) avisoH.transform.localScale = new Vector3(25f, 0.15f, 1f);
            if (avisoV != null) avisoV.transform.localScale = new Vector3(0.15f, 15f, 1f);
            yield return new WaitForSeconds(0.9f); 
            GameObject laserH = CriarObstaculo(prefabLaser, new Vector2(0, pontoAlvo.y), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            GameObject laserV = CriarObstaculo(prefabLaser, new Vector2(pontoAlvo.x, 0), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            if (laserH != null) laserH.transform.localScale = new Vector3(25f, 1.2f, 1f);
            if (laserV != null) laserV.transform.localScale = new Vector3(1.2f, 15f, 1f);
        }
    }

    private IEnumerator Desafio_LabirintoRitmico()
    {
        for (int onda = 0; onda < 3; onda++) {
            float buracoY = Random.Range(-2.5f, 2.5f); 
            GameObject avisoCima = CriarObstaculo(prefabQuadrado, new Vector2(11f, buracoY + 5.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 9f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            GameObject avisoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(11f, buracoY - 5.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 9f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            if (avisoCima != null) avisoCima.transform.localScale = new Vector3(1.5f, 8f, 1f);
            if (avisoBaixo != null) avisoBaixo.transform.localScale = new Vector3(1.5f, 8f, 1f);
            yield return new WaitForSeconds(0.6f);
            GameObject blocoCima = CriarObstaculo(prefabQuadrado, new Vector2(11f, buracoY + 5.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 9f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            GameObject blocoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(11f, buracoY - 5.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 9f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            if (blocoCima != null) blocoCima.transform.localScale = new Vector3(1.5f, 8f, 1f);
            if (blocoBaixo != null) blocoBaixo.transform.localScale = new Vector3(1.5f, 8f, 1f);
            yield return new WaitForSeconds(0.4f);
        }
    }

    private IEnumerator Desafio_GradeDeLasers()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 2.5f), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -2.5f), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(4f, 0), Vector2.zero, new Vector3(0.15f, 15f, 1f), true, 0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-4f, 0), Vector2.zero, new Vector3(0.15f, 15f, 1f), true, 0.9f);
        yield return new WaitForSeconds(0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 2.5f), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.3f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -2.5f), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.3f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(4f, 0), Vector2.zero, new Vector3(1.2f, 15f, 1f), false, 0.3f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-4f, 0), Vector2.zero, new Vector3(1.2f, 15f, 1f), false, 0.3f);
    }

    private IEnumerator Desafio_OndaSenoidal()
    {
        float y = GameObject.FindGameObjectWithTag("Player")?.transform.position.y ?? 0f;
        CriarObstaculo(prefabCirculo, new Vector2(10f, y), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.left, 7f, 0.8f, ObstaculoAvancado.TipoEntrada.FadeIn, 3f, true);
        yield return new WaitForSeconds(0.8f);
        for(int i=0; i<4; i++){
            CriarObstaculo(prefabCirculo, new Vector2(11f, y + Random.Range(-0.5f, 0.5f)), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.left, 7f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator Desafio_PrisaoQuadrada()
    {
        Transform jogador = GameObject.FindGameObjectWithTag("Player")?.transform;
        if(jogador != null){
            Vector2 alvo = jogador.position;
            CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, 8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 8f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, -8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 8f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            CriarObstaculo(prefabQuadrado, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 8f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            CriarObstaculo(prefabQuadrado, new Vector2(-12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 8f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            yield return new WaitForSeconds(1f);
            CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, 8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, -8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            CriarObstaculo(prefabQuadrado, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            CriarObstaculo(prefabQuadrado, new Vector2(-12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        }
    }

    private IEnumerator Desafio_EsmagadorVertical()
    {
        float xBase = GameObject.FindGameObjectWithTag("Player")?.transform.position.x ?? 0f;
        GameObject avisoCima = CriarObstaculo(prefabQuadrado, new Vector2(xBase, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 9f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        GameObject avisoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(xBase, -7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 9f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        if(avisoCima != null) avisoCima.transform.localScale = new Vector3(6f, 2f, 1f);
        if(avisoBaixo != null) avisoBaixo.transform.localScale = new Vector3(6f, 2f, 1f);
        yield return new WaitForSeconds(0.9f);
        GameObject paredeCima = CriarObstaculo(prefabQuadrado, new Vector2(xBase, 8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        GameObject paredeBaixo = CriarObstaculo(prefabQuadrado, new Vector2(xBase, -8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 10f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if(paredeCima != null) paredeCima.transform.localScale = new Vector3(6f, 2f, 1f);
        if(paredeBaixo != null) paredeBaixo.transform.localScale = new Vector3(6f, 2f, 1f);
    }

    private IEnumerator Desafio_ExplosaoEmCadeia()
    {
        for(float i = -7f; i <= 7f; i += 3.5f) {
            Vector2 pos = new Vector2(i, Random.Range(-3f, 3f));
            CriarObstaculo(prefabCirculo, pos, ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.8f, ObstaculoAvancado.TipoEntrada.FadeIn, 0.1f, true);
            StartCoroutine(AtrasarExplosao(pos, 0.8f));
            yield return new WaitForSeconds(0.15f);
        }
    }

    private IEnumerator Desafio_MetralhadoraEsquerda()
    {
        float yAlvo = Random.Range(-4f, 4f);
        CriarObstaculo(prefabTriangulo, new Vector2(-12f, yAlvo), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 14f, 0.8f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        yield return new WaitForSeconds(0.8f);
        for(int i=0; i<6; i++){
            CriarObstaculo(prefabTriangulo, new Vector2(-13f, yAlvo + Random.Range(-0.8f, 0.8f)), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 16f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            yield return new WaitForSeconds(0.12f);
        }
    }

    private IEnumerator Desafio_MetralhadoraDireita()
    {
        float yBase = GameObject.FindGameObjectWithTag("Player")?.transform.position.y ?? 0f;
        CriarObstaculo(prefabTriangulo, new Vector2(12f, yBase), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 14f, 0.8f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        yield return new WaitForSeconds(0.8f);
        for(int i=0; i<5; i++){
            CriarObstaculo(prefabTriangulo, new Vector2(13f, yBase + Random.Range(-1.2f, 1.2f)), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 14f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            yield return new WaitForSeconds(0.12f);
        }
    }

    private IEnumerator Desafio_BumeranguesVerticais()
    {
        float xAlvo = Random.Range(-6f, 6f);
        CriarObstaculo(prefabTriangulo, new Vector2(xAlvo, 8f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.down, 10f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.GirarLoucamente, 6f, true);
        CriarObstaculo(prefabTriangulo, new Vector2(-xAlvo, -8f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.up, 10f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.GirarLoucamente, 6f, true);
        yield return new WaitForSeconds(0.9f);
        CriarObstaculo(prefabTriangulo, new Vector2(xAlvo, 8f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.down, 10f, 4f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 6f, false);
        CriarObstaculo(prefabTriangulo, new Vector2(-xAlvo, -8f), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.up, 10f, 4f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 6f, false);
    }

    private IEnumerator Desafio_ZigueZagueDuplo()
    {
        float yBase = Random.Range(-2f, 2f);
        CriarObstaculo(prefabQuadrado, new Vector2(-12f, yBase + 3f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.right, 9f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 4f, true);
        CriarObstaculo(prefabQuadrado, new Vector2(12f, yBase - 3f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.left, 9f, 0.9f, ObstaculoAvancado.TipoEntrada.FadeIn, 4f, true);
        yield return new WaitForSeconds(0.9f);
        CriarObstaculo(prefabQuadrado, new Vector2(-13f, yBase + 3f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.right, 10f, 5f, ObstaculoAvancado.TipoEntrada.Nenhum, 4f, false);
        CriarObstaculo(prefabQuadrado, new Vector2(13f, yBase - 3f), ObstaculoAvancado.TipoMovimento.ZigueZague, Vector2.left, 10f, 5f, ObstaculoAvancado.TipoEntrada.Nenhum, 4f, false);
    }

    private IEnumerator Desafio_InvasaoDeCirculos()
    {
        for(int i=0; i<12; i++){
            Vector2 pos = new Vector2(Random.Range(-8.5f, 8.5f), Random.Range(-4.8f, 4.8f));
            CriarObstaculo(prefabCirculo, pos, ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 1.0f, ObstaculoAvancado.TipoEntrada.FadeIn, 0.12f, true);
            StartCoroutine(AtrasarExplosao(pos, 1.0f));
            yield return new WaitForSeconds(0.08f);
        }
    }

    private IEnumerator Desafio_CorredorApertado()
    {
        float yBuraco = GameObject.FindGameObjectWithTag("Player")?.transform.position.y ?? 0f;
        GameObject avisoCima = CriarObstaculo(prefabQuadrado, new Vector2(10f, yBuraco + 6.5f), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0.1f, true);
        GameObject avisoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(10f, yBuraco - 6.5f), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0.1f, true);
        if(avisoCima != null) avisoCima.transform.localScale = new Vector3(20f, 10f, 1f);
        if(avisoBaixo != null) avisoBaixo.transform.localScale = new Vector3(20f, 10f, 1f);
        yield return new WaitForSeconds(1f);
        GameObject blocoCima = CriarObstaculo(prefabQuadrado, new Vector2(15f, yBuraco + 6.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 7f, 6f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        GameObject blocoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(15f, yBuraco - 6.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 7f, 6f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if(blocoCima != null) blocoCima.transform.localScale = new Vector3(20f, 10f, 1f);
        if(blocoBaixo != null) blocoBaixo.transform.localScale = new Vector3(20f, 10f, 1f);
    }

    private IEnumerator Desafio_ChuvaDiagonal()
    {
        Vector2 direcao = new Vector2(-1, -1).normalized;
        for(int i=0; i<6; i++){
            float xStart = Random.Range(-10f, 10f);
            CriarObstaculo(prefabTriangulo, new Vector2(xStart, 7f), ObstaculoAvancado.TipoMovimento.Reto, direcao, 12f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.GirarLoucamente, 0f, true);
            yield return new WaitForSeconds(0.6f);
            CriarObstaculo(prefabTriangulo, new Vector2(xStart, 7f), ObstaculoAvancado.TipoMovimento.Reto, direcao, 12f, 4f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 0f, false);
            yield return new WaitForSeconds(0.12f);
        }
    }

    private IEnumerator Desafio_Tsunami()
    {
        float yGap = Random.Range(-3f, 3f);
        GameObject avisoCima = CriarObstaculo(prefabQuadrado, new Vector2(10f, yGap + 7.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        GameObject avisoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(10f, yGap - 7.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        if(avisoCima != null) avisoCima.transform.localScale = new Vector3(2.5f, 12f, 1f);
        if(avisoBaixo != null) avisoBaixo.transform.localScale = new Vector3(2.5f, 12f, 1f);
        yield return new WaitForSeconds(1f);
        GameObject blocoCima = CriarObstaculo(prefabQuadrado, new Vector2(12f, yGap + 7.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 5f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        GameObject blocoBaixo = CriarObstaculo(prefabQuadrado, new Vector2(12f, yGap - 7.5f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 6f, 5f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if(blocoCima != null) blocoCima.transform.localScale = new Vector3(2.5f, 12f, 1f);
        if(blocoBaixo != null) blocoBaixo.transform.localScale = new Vector3(2.5f, 12f, 1f);
    }

    private IEnumerator Desafio_PulsarMortal()
    {
        Vector2 centro = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
        CriarObstaculo(prefabCirculo, centro, ObstaculoAvancado.TipoMovimento.PulsarEscala, Vector2.zero, 0f, 1.2f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 10f, true);
        yield return new WaitForSeconds(1.2f);
        CriarObstaculo(prefabCirculo, centro, ObstaculoAvancado.TipoMovimento.Inchar, Vector2.zero, 12f, 0.5f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
    }

    private IEnumerator Desafio_CercoDeLasers()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 4.5f), Vector2.zero, new Vector3(25f, 0.1f, 1f), true, 1f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -4.5f), Vector2.zero, new Vector3(25f, 0.1f, 1f), true, 1f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(8.5f, 0), Vector2.zero, new Vector3(0.1f, 15f, 1f), true, 1f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-8.5f, 0), Vector2.zero, new Vector3(0.1f, 15f, 1f), true, 1f);
        yield return new WaitForSeconds(1f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 4.5f), Vector2.down, new Vector3(25f, 1.2f, 1f), false, 2f, 2f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -4.5f), Vector2.up, new Vector3(25f, 1.2f, 1f), false, 2f, 2f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(8.5f, 0), Vector2.left, new Vector3(1.2f, 15f, 1f), false, 2f, 2f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-8.5f, 0), Vector2.right, new Vector3(1.2f, 15f, 1f), false, 2f, 2f);
    }

    private IEnumerator Desafio_TrioDeMeteoros()
    {
        for(int i=0; i<3; i++){
            float xStart = Random.Range(-7f, 7f);
            CriarObstaculo(prefabTriangulo, new Vector2(xStart, 7f), ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.7f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 0.1f, true);
            yield return new WaitForSeconds(0.7f);
            ObstaculoAvancado.TipoMovimento mov = Random.value > 0.5f ? ObstaculoAvancado.TipoMovimento.Reto : ObstaculoAvancado.TipoMovimento.ZigueZague;
            CriarObstaculo(prefabTriangulo, new Vector2(xStart, 7f), mov, Vector2.down, 12f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator Desafio_VassouraDeLasers()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(-12f, 0f), Vector2.right, new Vector3(1.5f, 20f, 1f), true, 1.2f, 9f);
        yield return new WaitForSeconds(1.2f);
        for(int i=0; i<3; i++){
            CriarObstaculoEspecial(prefabLaser, new Vector2(-13f, Random.Range(-4f, 4f)), Vector2.right, new Vector3(1.2f, 10f, 1f), false, 2f, 14f);
            yield return new WaitForSeconds(0.12f);
        }
    }

    private IEnumerator Desafio_CaosTotal()
    {
        int index1 = Random.Range(0, 10);
        int index2 = Random.Range(10, 24);
        LancarDesafioUnico(index1);
        yield return new WaitForSeconds(0.4f);
        LancarDesafioUnico(index2);
    }

    private IEnumerator Desafio_ParedeComBuracoVertical()
    {
        float buracoY = Random.Range(-3f, 3f);
        for(float y = -5f; y <= 5f; y += 1.5f) {
            if (Mathf.Abs(y - buracoY) > 1.2f) { 
                CriarObstaculo(prefabQuadrado, new Vector2(12f, y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 10f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            }
        }
        yield return null;
    }

    private IEnumerator Desafio_ParedeComBuracoHorizontal()
    {
        float buracoX = Random.Range(-6f, 6f);
        for(float x = -9f; x <= 9f; x += 1.5f) {
            if (Mathf.Abs(x - buracoX) > 1.2f) {
                CriarObstaculo(prefabQuadrado, new Vector2(x, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 10f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            }
        }
        yield return null;
    }

    private IEnumerator Desafio_EmboscadaTriangular()
    {
        Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
        CriarObstaculo(prefabTriangulo, new Vector2(alvo.x, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 12f, 2f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 0f, true);
        CriarObstaculo(prefabTriangulo, new Vector2(alvo.x, -7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 12f, 2f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 0f, true);
        CriarObstaculo(prefabTriangulo, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 12f, 2f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 0f, true);
        CriarObstaculo(prefabTriangulo, new Vector2(-12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 12f, 2f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.PiscarAviso, 0f, true);
        yield return new WaitForSeconds(0.8f);
        CriarObstaculo(prefabTriangulo, new Vector2(alvo.x, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 18f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        CriarObstaculo(prefabTriangulo, new Vector2(alvo.x, -7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 18f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        CriarObstaculo(prefabTriangulo, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 18f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        CriarObstaculo(prefabTriangulo, new Vector2(-12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 18f, 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
    }

    private IEnumerator Desafio_LasersGemeosH()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 2f), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.8f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -2f), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.8f);
        yield return new WaitForSeconds(0.8f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 2f), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.4f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, -2f), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.4f);
    }

    private IEnumerator Desafio_LasersGemeosV()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(3f, 0), Vector2.zero, new Vector3(0.15f, 15f, 1f), true, 0.8f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-3f, 0), Vector2.zero, new Vector3(0.15f, 15f, 1f), true, 0.8f);
        yield return new WaitForSeconds(0.8f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(3f, 0), Vector2.zero, new Vector3(1.2f, 15f, 1f), false, 0.4f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-3f, 0), Vector2.zero, new Vector3(1.2f, 15f, 1f), false, 0.4f);
    }

    private IEnumerator Desafio_CampoMinadoDenso()
    {
        for(int i=0; i<15; i++){
            Vector2 pos = new Vector2(Random.Range(-8f, 8f), Random.Range(-4.5f, 4.5f));
            CriarObstaculo(prefabCirculo, pos, ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 1.5f, ObstaculoAvancado.TipoEntrada.FadeIn, 0.1f, true);
            StartCoroutine(AtrasarExplosao(pos, 1.5f + Random.Range(0f, 0.5f)));
            yield return new WaitForSeconds(0.05f);
        }
    }

    private IEnumerator Desafio_OndasCruzadas()
    {
        CriarObstaculo(prefabCirculo, new Vector2(10f, 2f), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.left, 7f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
        CriarObstaculo(prefabCirculo, new Vector2(-10f, -2f), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.right, 7f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
        yield return new WaitForSeconds(0.5f);
        CriarObstaculo(prefabCirculo, new Vector2(2f, 7f), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.down, 7f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
        CriarObstaculo(prefabCirculo, new Vector2(-2f, -7f), ObstaculoAvancado.TipoMovimento.OndaSenoidal, Vector2.up, 7f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 3f, false);
    }

    private IEnumerator Desafio_VentoForteEsquerda()
    {
        for(int i=0; i<10; i++){
            CriarObstaculo(prefabTriangulo, new Vector2(-12f, Random.Range(-4.5f, 4.5f)), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, Random.Range(18f, 25f), 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator Desafio_VentoForteDireita()
    {
        for(int i=0; i<10; i++){
            CriarObstaculo(prefabTriangulo, new Vector2(12f, Random.Range(-4.5f, 4.5f)), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, Random.Range(18f, 25f), 2f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator Desafio_PisadasDeGigante()
    {
        for(int i=0; i<4; i++){
            Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
            GameObject gigante = CriarObstaculo(prefabQuadrado, alvo, ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            if(gigante != null) gigante.transform.localScale = new Vector3(4f, 4f, 1f);
            yield return new WaitForSeconds(0.6f);
            GameObject giganteReal = CriarObstaculo(prefabQuadrado, alvo, ObstaculoAvancado.TipoMovimento.TremerAviso, Vector2.zero, 0f, 0.3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            if(giganteReal != null) giganteReal.transform.localScale = new Vector3(4f, 4f, 1f);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator Desafio_LaserPulsante()
    {
        float altura = GameObject.FindGameObjectWithTag("Player")?.transform.position.y ?? 0f;
        for(int i=0; i<3; i++){
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, altura), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.3f);
            yield return new WaitForSeconds(0.3f);
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, altura), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.2f);
            yield return new WaitForSeconds(0.2f);
        }
    }

    private IEnumerator Desafio_CirculoFechando()
    {
        int qtd = 12;
        float raio = 10f;
        Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
        for(int i=0; i<qtd; i++){
            float angulo = i * Mathf.PI * 2 / qtd;
            Vector2 pos = new Vector2(alvo.x + Mathf.Cos(angulo) * raio, alvo.y + Mathf.Sin(angulo) * raio);
            Vector2 dir = (alvo - pos).normalized;
            CriarObstaculo(prefabCirculo, pos, ObstaculoAvancado.TipoMovimento.Reto, dir, 8f, 3f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        }
        yield return null;
    }

    private IEnumerator Desafio_CruzInvertida()
    {
        CriarObstaculoEspecial(prefabLaser, new Vector2(4f, 2.5f), Vector2.zero, new Vector3(25f, 0.15f, 1f), true, 0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-4f, -2.5f), Vector2.zero, new Vector3(0.15f, 15f, 1f), true, 0.9f);
        yield return new WaitForSeconds(0.9f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(0, 2.5f), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.4f);
        CriarObstaculoEspecial(prefabLaser, new Vector2(-4f, 0), Vector2.zero, new Vector3(1.2f, 15f, 1f), false, 0.4f);
    }

    private IEnumerator Desafio_BumerangueAssassino()
    {
        Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
        CriarObstaculo(prefabTriangulo, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.left, 18f, 0.5f, ObstaculoAvancado.TipoEntrada.FadeIn | ObstaculoAvancado.TipoEntrada.GirarLoucamente, 8f, true);
        yield return new WaitForSeconds(0.5f);
        CriarObstaculo(prefabTriangulo, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Bumerangue, Vector2.left, 20f, 4f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 8f, false);
    }

    private IEnumerator Desafio_LabirintoVertical()
    {
        for (int onda = 0; onda < 3; onda++) {
            float buracoX = Random.Range(-5f, 5f); 
            GameObject avisoEsq = CriarObstaculo(prefabQuadrado, new Vector2(buracoX - 6f, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 9f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            GameObject avisoDir = CriarObstaculo(prefabQuadrado, new Vector2(buracoX + 6f, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 9f, 0.6f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
            if (avisoEsq != null) avisoEsq.transform.localScale = new Vector3(10f, 1.5f, 1f);
            if (avisoDir != null) avisoDir.transform.localScale = new Vector3(10f, 1.5f, 1f);
            yield return new WaitForSeconds(0.6f);
            GameObject blocoEsq = CriarObstaculo(prefabQuadrado, new Vector2(buracoX - 6f, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 9f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            GameObject blocoDir = CriarObstaculo(prefabQuadrado, new Vector2(buracoX + 6f, 7f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 9f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
            if (blocoEsq != null) blocoEsq.transform.localScale = new Vector3(10f, 1.5f, 1f);
            if (blocoDir != null) blocoDir.transform.localScale = new Vector3(10f, 1.5f, 1f);
            yield return new WaitForSeconds(0.4f);
        }
    }

    private IEnumerator Desafio_LaserVarredorBaixoCima()
    {
        for(float y = -4f; y <= 4f; y += 2f){
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, y), Vector2.zero, new Vector3(25f, 0.1f, 1f), true, 0.3f);
            yield return new WaitForSeconds(0.3f);
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, y), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.2f);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator Desafio_LaserVarredorCimaBaixo()
    {
        for(float y = 4f; y >= -4f; y -= 2f){
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, y), Vector2.zero, new Vector3(25f, 0.1f, 1f), true, 0.3f);
            yield return new WaitForSeconds(0.3f);
            CriarObstaculoEspecial(prefabLaser, new Vector2(0, y), Vector2.zero, new Vector3(25f, 1.2f, 1f), false, 0.2f);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator Desafio_ParedaoEsquerdo()
    {
        GameObject aviso = CriarObstaculo(prefabQuadrado, new Vector2(-12f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 7f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        if(aviso != null) aviso.transform.localScale = new Vector3(3f, 12f, 1f);
        yield return new WaitForSeconds(1f);
        GameObject parede = CriarObstaculo(prefabQuadrado, new Vector2(-12f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 14f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if(parede != null) parede.transform.localScale = new Vector3(3f, 12f, 1f);
    }

    private IEnumerator Desafio_ParedaoDireito()
    {
        GameObject aviso = CriarObstaculo(prefabQuadrado, new Vector2(12f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 7f, 1f, ObstaculoAvancado.TipoEntrada.FadeIn, 0f, true);
        if(aviso != null) aviso.transform.localScale = new Vector3(3f, 12f, 1f);
        yield return new WaitForSeconds(1f);
        GameObject parede = CriarObstaculo(prefabQuadrado, new Vector2(12f, 0f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 14f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        if(parede != null) parede.transform.localScale = new Vector3(3f, 12f, 1f);
    }

    private IEnumerator Desafio_TsunamiTriplo()
    {
        StartCoroutine(Desafio_Tsunami());
        yield return new WaitForSeconds(0.6f);
        StartCoroutine(Desafio_Tsunami());
        yield return new WaitForSeconds(0.6f);
        StartCoroutine(Desafio_Tsunami());
    }

    private IEnumerator Desafio_ChuvaEstelar()
    {
        for(int i=0; i<15; i++){
            float x = Random.Range(-9f, 9f);
            CriarObstaculo(prefabTriangulo, new Vector2(x, 6f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, Random.Range(10f, 20f), 3f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 0f, false);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator Desafio_GaiolaRotativa()
    {
        Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
        CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, 8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.down, 4f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        CriarObstaculo(prefabQuadrado, new Vector2(alvo.x, -8f), ObstaculoAvancado.TipoMovimento.Reto, Vector2.up, 4f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        yield return new WaitForSeconds(1f);
        CriarObstaculo(prefabQuadrado, new Vector2(12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.left, 4f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
        CriarObstaculo(prefabQuadrado, new Vector2(-12f, alvo.y), ObstaculoAvancado.TipoMovimento.Reto, Vector2.right, 4f, 4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false);
    }

    private IEnumerator Desafio_TiroAoAlvo()
    {
        for(int i=0; i<5; i++){
            Vector2 alvo = GameObject.FindGameObjectWithTag("Player")?.transform.position ?? Vector2.zero;
            Vector2 pos = new Vector2(Random.Range(-10f, 10f), 7f);
            Vector2 dir = (alvo - pos).normalized;
            CriarObstaculo(prefabTriangulo, pos, ObstaculoAvancado.TipoMovimento.Reto, dir, 15f, 3f, ObstaculoAvancado.TipoEntrada.GirarLoucamente, 0f, false);
            yield return new WaitForSeconds(0.3f);
        }
    }

    private IEnumerator Desafio_XadrezMortal()
    {
        for(float x = -8f; x <= 8f; x += 3f){
            for(float y = -4f; y <= 4f; y += 3f){
                if (Random.value > 0.5f) {
                    CriarObstaculo(prefabCirculo, new Vector2(x,y), ObstaculoAvancado.TipoMovimento.Inchar, Vector2.zero, 15f, 0.5f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false, 1.2f);
                }
            }
        }
        yield return null;
    }

    private IEnumerator Desafio_InfernoFinal()
    {
        StartCoroutine(Desafio_CercoDeLasers());
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(Desafio_InvasaoDeCirculos());
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(Desafio_VentoForteEsquerda());
    }

    // ==========================================
    // FUNÇÕES AUXILIARES
    // ==========================================

    private GameObject CriarObstaculo(GameObject prefab, Vector2 posicao, ObstaculoAvancado.TipoMovimento mov, Vector2 dir, float vel, float vida, ObstaculoAvancado.TipoEntrada entrada, float forca = 0f, bool ehAviso = false, float tamanhoMax = 1.5f)
    {
        if (prefab == null) return null;
        GameObject obj = Instantiate(prefab, posicao, Quaternion.identity);
        obj.transform.localScale = obj.transform.localScale * multiplicadorDeTamanho;
        float velocidadeFinal = vel * (multiplicadorDeDificuldade * 0.7f);
        ObstaculoAvancado script = obj.GetComponent<ObstaculoAvancado>();
        if (script != null) script.ConfigurarInimigo(mov, dir, velocidadeFinal, vida, forca, entrada, ehAviso, tamanhoMax);
        return obj;
    }

    private GameObject CriarObstaculoEspecial(GameObject prefab, Vector2 posicao, Vector2 dir, Vector3 escalaForcada, bool ehAviso, float vida = 0.8f, float vel = 5f, float forcaExtra = 0f)
    {
        if (prefab == null) return null;
        GameObject obj = Instantiate(prefab, posicao, Quaternion.identity);
        obj.transform.localScale = escalaForcada * multiplicadorDeTamanho; 
        float velocidadeFinal = vel * (multiplicadorDeDificuldade * 0.7f);
        ObstaculoAvancado script = obj.GetComponent<ObstaculoAvancado>();
        if (script != null) script.ConfigurarInimigo(ehAviso ? ObstaculoAvancado.TipoMovimento.TremerAviso : ObstaculoAvancado.TipoMovimento.Reto, dir, velocidadeFinal, vida, forcaExtra, ehAviso ? ObstaculoAvancado.TipoEntrada.FadeIn : ObstaculoAvancado.TipoEntrada.Nenhum, ehAviso, 0f);
        return obj;
    }
    
    private IEnumerator AtrasarExplosao(Vector2 pos, float tempo)
    {
        yield return new WaitForSeconds(tempo);
        CriarObstaculo(prefabCirculo, pos, ObstaculoAvancado.TipoMovimento.Inchar, Vector2.zero, 12f, 0.4f, ObstaculoAvancado.TipoEntrada.Nenhum, 0f, false, 2f);
    }
}