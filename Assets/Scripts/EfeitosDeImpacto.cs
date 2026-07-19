using UnityEngine;
using UnityEngine.UI; 
using System.Collections;

public class EfeitosDeImpacto : MonoBehaviour
{
    [Header("Efeito no Jogador")]
    public SpriteRenderer spriteRenderer;
    public Color corDeDano = Color.white;
    public float tempoDoFlash = 0.08f;

    [Header("Efeito na Tela Inteira (Screen Flash)")]
    public Image telaDeFlash;
    public float intensidadeDoFlash = 0.6f;
    public float velocidadeDeSumiço = 3f;

    [Header("Efeitos Físicos (Peso)")]
    [Tooltip("Força do tremor da câmera")]
    public float magnitudeTremor = 0.3f;
    public float duracaoTremor = 0.2f;

    [Header("Congelamento de Tempo")]
    public float tempoCongelado = 0.05f;

    private Color corOriginal;
    private bool estaSofrendoDano = false;

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) corOriginal = spriteRenderer.color;

        if (telaDeFlash != null)
        {
            Color c = telaDeFlash.color;
            c.a = 0f;
            telaDeFlash.color = c;
        }
    }

    // Retiramos o argumento de posição do inimigo daqui
    public void ReceberImpacto() 
    {
        if (estaSofrendoDano || !gameObject.activeInHierarchy) return; 
        
        StartCoroutine(RotinaDeImpacto());

        if (telaDeFlash != null) StartCoroutine(RotinaFlashTela());

        // A câmera continua tremendo
        if (TremorDeCamera.instancia != null)
        {
            TremorDeCamera.instancia.Tremer(duracaoTremor, magnitudeTremor);
        }
    }

    private IEnumerator RotinaDeImpacto()
    {
        estaSofrendoDano = true;

        if (spriteRenderer != null) spriteRenderer.color = corDeDano;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(tempoCongelado);

        Time.timeScale = 1f;

        yield return new WaitForSeconds(tempoDoFlash);

        if (spriteRenderer != null) spriteRenderer.color = corOriginal;

        estaSofrendoDano = false;
    }

    private IEnumerator RotinaFlashTela()
    {
        Color c = telaDeFlash.color;
        c.a = intensidadeDoFlash;
        telaDeFlash.color = c;

        while (telaDeFlash.color.a > 0)
        {
            c.a -= velocidadeDeSumiço * Time.unscaledDeltaTime; 
            telaDeFlash.color = c;
            yield return null; 
        }
    }
}