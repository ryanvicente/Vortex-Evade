using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class GerenciadorFase : MonoBehaviour
{
    [Header("Sistemas da Fase")]
    public AudioSource musicaDaFase;
    
    [Header("UI")]
    public GameObject telaInicio;
    public GameObject telaPause;
    [Tooltip("Arraste o seu painel de Fase Concluída/Vitória aqui")]
    public GameObject telaVitoria;
    public TextMeshProUGUI textoAperteQualquerTecla;

    [Header("Scripts para Controlar")]
    // Tipado diretamente para DiretorDeDesafios para acesso direto ao ResetarDiretor()
    public DiretorDeDesafios diretorDeDesafios; 
    public MonoBehaviour jogadorController;
    public MonoBehaviour cronometroScript; 

    private bool esperandoInicio = true;
    private bool jogoPausado = false;
    private bool faseFinalizada = false;

    void Awake()
    {
        Time.timeScale = 0f;
        ControlarScripts(false);
    }

    void Start()
    {
        telaInicio.SetActive(true);
        telaPause.SetActive(false);
        if (telaVitoria) telaVitoria.SetActive(false); // Esconde a vitória no começo
        
        if (textoAperteQualquerTecla) StartCoroutine(PiscarTexto());
    }

    void Update()
    {
        // Se o jogador já venceu, ignora os comandos de pause e início
        if (faseFinalizada) return; 

        // 1. Início do jogo
        if (esperandoInicio)
        {
            if (Keyboard.current.anyKey.wasPressedThisFrame)
            {
                IniciarFase();
            }
            return;
        }

        // 2. Pause
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            AlternarPause();
        }
    }

    public void DeclararVitoria()
    {
        if (faseFinalizada) return;
        
        faseFinalizada = true;
        Time.timeScale = 0f; // Congela a física
        ControlarScripts(false); // Trava o movimento do jogador e do diretor
        
        if (telaVitoria) telaVitoria.SetActive(true); // Exibe a interface de vitória
        
        Debug.Log("<color=yellow>Gerenciador: FASE CONCLUÍDA!</color>");
    }

    public void AlternarPause()
    {
        // Se a fase já acabou, não deixa pausar/despausar por cima da tela de vitória
        if (faseFinalizada) return; 

        jogoPausado = !jogoPausado;
        telaPause.SetActive(jogoPausado);
        
        // Congela ou descongela o tempo
        Time.timeScale = jogoPausado ? 0f : 1f;
        
        // Trava ou libera os scripts
        ControlarScripts(!jogoPausado);

        if (diretorDeDesafios != null && diretorDeDesafios.musica != null)
        {
            if (jogoPausado) 
                diretorDeDesafios.musica.Pause();
            else 
                diretorDeDesafios.musica.UnPause();
        }
    }

    public void BotaoContinuar() 
    {
        AlternarPause(); 
    }

    public void BotaoSelecaoFases() 
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("SelecaoFases"); 
    }

    public void BotaoMenuPrincipal() 
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal"); 
    }

    public void BotaoSair() 
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; 
        #else
            Application.Quit(); 
        #endif
    }

    private void IniciarFase()
    {
        esperandoInicio = false;
        telaInicio.SetActive(false);
        
        if (diretorDeDesafios != null) 
        {
            diretorDeDesafios.ResetarDiretor();
        }
        
        Time.timeScale = 1f;
        ControlarScripts(true);
    }

    private void ControlarScripts(bool estado)
    {
        if (diretorDeDesafios) diretorDeDesafios.enabled = estado;
        if (jogadorController) jogadorController.enabled = estado;
        if (cronometroScript) cronometroScript.enabled = estado;
    }

    public void BotaoReiniciar() 
    { 
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
    }

    private IEnumerator PiscarTexto()
    {
        while (esperandoInicio)
        {
            textoAperteQualquerTecla.enabled = !textoAperteQualquerTecla.enabled;
            yield return new WaitForSecondsRealtime(0.5f);
        }
        textoAperteQualquerTecla.enabled = true;
    }
}