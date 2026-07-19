using UnityEngine;
using UnityEngine.SceneManagement;

public class TelaDeDerrota : MonoBehaviour
{
    public static TelaDeDerrota instancia; 

    [Header("Interface")]
    public GameObject painelGameOver;

    [Header("Áudio")]
    public AudioLowPassFilter filtroAbafado;
    public AudioSource musica; 

    void Awake()
    {
        instancia = this;
        if (painelGameOver != null) painelGameOver.SetActive(false);
        if (filtroAbafado != null) filtroAbafado.enabled = false;
    }

    public void AcionarGameOver()
    {
        //Mostra a tela
        if (painelGameOver != null) painelGameOver.SetActive(true);

        //Abafa o som e deixa a música um pouco mais lenta/arrastada
        if (filtroAbafado != null) filtroAbafado.enabled = true;
        if (musica != null) musica.pitch = 0.85f; 

        //Pausa o jogo (os inimigos e tiros param na hora)
        Time.timeScale = 0f;
    }

    public void BotaoReiniciar()
    {
        //Esconde a tela de Game Over e despausa o jogo
        if (painelGameOver != null) painelGameOver.SetActive(false);
        Time.timeScale = 1f; 
        
        //Tira o filtro abafado 
        if (filtroAbafado != null) filtroAbafado.enabled = false;

        //Para, zera, reseta o pitch e toca de novo!
        if (musica != null)
        {
            musica.Stop();
            musica.time = 0f; 
            musica.pitch = 1f;
            musica.Play();
        }

        // ==========================================
        // RESSUSCITA O JOGADOR
        // ==========================================
        JogadorVida vidaDoJogador = FindAnyObjectByType<JogadorVida>();
        if (vidaDoJogador != null)
        {
            vidaDoJogador.ReviverJogador();
        }
        // ==========================================

        //Procura quem está mandando na fase atual
        
        // Tenta achar o Diretor de Desafios (Fase do JSON)
        DiretorDeDesafios diretorDesafios = FindAnyObjectByType<DiretorDeDesafios>();
        if (diretorDesafios != null)
        {
            diretorDesafios.ReiniciarFaseAtual();
            return;
        }

        // Se não achou, tenta achar o Diretor Automático (Fase da IA)
        DiretorAutomatico diretorAutomatico = FindAnyObjectByType<DiretorAutomatico>();
        if (diretorAutomatico != null)
        {
            diretorAutomatico.ReiniciarFaseAtual();
            return; // Achou e reiniciou!
        }

        // Se chegou aqui, significa que a cena não tem nenhum dos dois
        Debug.LogError("Erro: Nenhum Diretor (nem de Desafios, nem Automático) foi encontrado na cena!");
    }

    public void BotaoOutraMusica()
    {
        //Apaga a música salva da memória da Unity!
        PlayerPrefs.DeleteKey("MusicaAtual");

        //Garante que o tempo do jogo não fique pausado
        Time.timeScale = 1f;

        //Recarrega a cena atual do zero. 
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void BotaoVoltarFases()
    {
        // Despausa o jogo e carrega a tela de seleção de fases
        Time.timeScale = 1f;
        
        SceneManager.LoadScene("MenuPrincipal"); 
    }

    public void BotaoTrocarMusica()
    {
        //Apaga a música salva da memória (problemas de reiniciar a mesma musica antiga)
        PlayerPrefs.SetString("MusicaAtual", "");
        
        //Despausa o tempo
        Time.timeScale = 1f;
        
        //Reinicia a fase
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}