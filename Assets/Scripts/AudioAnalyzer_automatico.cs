using UnityEngine;
using System.Collections.Generic;
using System.Linq; 

public class AudioAnalyzer_automatico : MonoBehaviour
{
    [Header("Referências")]
    public AudioSource audioSource;

    [Header("Telas e Jogador (Para fazer o jogador esperar)")]
    [Tooltip("Arraste a sua tela preta de Carregamento aqui")]
    public GameObject painelDeCarregamento;
    [Tooltip("Arraste o seu Player aqui")]
    public GameObject jogadorPrincipal;

    [Header("Configurações de Análise Dinâmica")]
    public int tamanhoHistorico = 60;
    [Range(1.1f, 3.0f)] public float multiplicadorSensibilidade = 1.5f;
    public float volumeMinimoAbsoluto = 0.02f;
    public float intervaloMinimoEntreBatidas = 0.35f;

    [HideInInspector] public List<float> temposBatidas = new List<float>();

    private float proximaBatidaPermitida = 0f;
    private bool analisando = false;
    private Queue<float> historicoDeVolume = new Queue<float>();

    // --- VARIÁVEIS PARA O LAUDO DA IA ---
    private float somaVolumeGeral = 0f;
    private int framesDeAnalise = 0;

    void Start()
    {
        if (audioSource == null) 
            audioSource = GetComponent<AudioSource>();
    }

    public void IniciarAnalise()
    {
        if (painelDeCarregamento != null) painelDeCarregamento.SetActive(true);
        if (jogadorPrincipal != null) jogadorPrincipal.SetActive(false);

        temposBatidas.Clear();
        historicoDeVolume.Clear(); 
        
        somaVolumeGeral = 0f;
        framesDeAnalise = 0;
        
        analisando = true;
        proximaBatidaPermitida = 0f;
        
        if (audioSource != null)
        {
            // O jogo volta a ter som
            audioSource.mute = false;
            AudioListener.volume = 1f;
            
            // Pega o seu filtro abafado e liga ele para a música ficar com cara de "loading"
            AudioLowPassFilter filtro = audioSource.GetComponent<AudioLowPassFilter>();
            if (filtro != null) filtro.enabled = true;

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
    }

    void Update()
    {
        if (!analisando || audioSource == null || !audioSource.isPlaying) 
        {
            // Se estava analisando e a música acabou, chama a IA
            if (analisando && audioSource != null && !audioSource.isPlaying)
            {
                FinalizarAnaliseEChamarIA();
            }
            return;
        }

        //Coleta o espectro de áudio do exato frame atual
        float[] spectrum = new float[64];
        audioSource.GetSpectrumData(spectrum, 0, FFTWindow.Rectangular);

        //Calcula a energia (volume bruto) do frame atual
        float volumeAtual = 0f;
        for (int i = 0; i < spectrum.Length; i++)
        {
            volumeAtual += spectrum[i];
        }

        // Alimenta os dados gerais para o laudo final da IA
        somaVolumeGeral += volumeAtual;
        framesDeAnalise++;

        //Atualiza o histórico para criar a "Média Dinâmica"
        historicoDeVolume.Enqueue(volumeAtual);
        if (historicoDeVolume.Count > tamanhoHistorico)
        {
            historicoDeVolume.Dequeue(); // Joga fora o som mais antigo
        }

        if (historicoDeVolume.Count >= 10)
        {
            float mediaRecente = historicoDeVolume.Average();
            float limiteDinamicoAtual = mediaRecente * multiplicadorSensibilidade;

            if (volumeAtual > volumeMinimoAbsoluto && 
                volumeAtual > limiteDinamicoAtual && 
                audioSource.time > proximaBatidaPermitida)
            {
                temposBatidas.Add(audioSource.time);
                proximaBatidaPermitida = audioSource.time + intervaloMinimoEntreBatidas;
            }
        }
    }

    public void FinalizarAnaliseEChamarIA()
    {
        analisando = false;
        
        // 1. Cálculos de Inteligência: BPM e Energia da Música
        float duracaoMusica = audioSource.clip != null ? audioSource.clip.length : 1f;
        float bpmAproximado = (temposBatidas.Count / duracaoMusica) * 60f;
        float volumeMedio = somaVolumeGeral / Mathf.Max(1, framesDeAnalise);

        // 2. Determina a personalidade da música
        string ritmo;
        string regraExtraParaIA;

        if (bpmAproximado < 85f || volumeMedio < 0.05f)
        {
            ritmo = "LENTA E CALMA";
            regraExtraParaIA = "Atenção: Esta música é lenta ou tem poucas batidas! Para o jogo não ficar entediante, IGNORE a regra de Cooldown longo. Adicione mais combos nas batidas que encontrar e use ataques mais complexos e densos para desafiar o jogador!";
        }
        else if (bpmAproximado > 130f)
        {
            ritmo = "MUITO RÁPIDA E AGITADA";
            regraExtraParaIA = "Atenção: Esta música é extremamente rápida! Respeite estritamente os intervalos de respiro (cooldown) para não deixar a tela impossível de sobreviver.";
        }
        else
        {
            ritmo = "RITMO MÉDIO";
            regraExtraParaIA = "A música tem um ritmo balanceado. Mantenha as regras normais de distribuição e cooldown.";
        }

        // 3. Monta o Dossiê Completo que vai substituir o antigo array simples
        string temposFormatados = ObterTemposFormatados();
        
        string dossieMusicalParaIA = $@"
        [ANÁLISE DA MÚSICA ATUAL]
        - Perfil da Música: {ritmo}
        - Batidas Por Minuto (BPM): {bpmAproximado:F0}
        - Energia Média (Volume): {volumeMedio:F3}
        
        [REGRA DE BALANCEAMENTO DINÂMICO]: 
        {regraExtraParaIA}

        [LISTA DE BATIDAS DISPONÍVEIS (SEGUNDOS)]:
        {temposFormatados}
        ";

        Debug.Log("<color=yellow>Enviando Laudo Musical para a IA:</color>\n" + dossieMusicalParaIA);

        // 4. Envia o dossiê disfarçado de "dados da música"
        GeradorFaseIA gerador = FindFirstObjectByType<GeradorFaseIA>();
        if (gerador != null)
        {
            gerador.PedirFaseParaIA(dossieMusicalParaIA);
        }
        else
        {
            Debug.LogError("GeradorFaseIA não foi encontrado na cena!");
        }
    }

    public string ObterTemposFormatados()
    {
        if (temposBatidas == null || temposBatidas.Count == 0)
        {
            return "[]";
        }
        return "[" + string.Join(", ", temposBatidas.ConvertAll(t => t.ToString("F2", System.Globalization.CultureInfo.InvariantCulture))) + "]";
    }
}