using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using System.Runtime.InteropServices;
using System;

public class CarregadorDeMusica : MonoBehaviour
{
    [Header("Interface e Jogo")]
    [Tooltip("Coloque aqui o botão e a barra de texto agrupados")]
    public GameObject painelSetupMusica; 
    [Tooltip("Coloque o seu Player aqui")]
    public GameObject jogador;     
    
    [Header("Conexões")]
    public AudioSource audioSource;
    public TMP_InputField campoDeTextoCaminho; 

    void Start()
    {
        if (jogador != null) jogador.SetActive(false);
        if (painelSetupMusica != null) painelSetupMusica.SetActive(true);
        if (campoDeTextoCaminho != null) campoDeTextoCaminho.text = "";
        if (audioSource != null) audioSource.clip = null; 
    }

    public void BotaoCarregar()
    {
        string caminho = campoDeTextoCaminho.text;
        if (string.IsNullOrEmpty(caminho)) return;

        if (!caminho.StartsWith("file://"))
        {
            caminho = "file://" + caminho;
        }

        StartCoroutine(BaixarMusicaDoPC(caminho));
    }

    private IEnumerator BaixarMusicaDoPC(string url)
    {
        AudioType tipoDeAudio = AudioType.UNKNOWN;
        if (url.ToLower().EndsWith(".mp3")) tipoDeAudio = AudioType.MPEG;
        else if (url.ToLower().EndsWith(".wav")) tipoDeAudio = AudioType.WAV;
        else if (url.ToLower().EndsWith(".ogg")) tipoDeAudio = AudioType.OGGVORBIS;

        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, tipoDeAudio))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Erro ao carregar a música: " + www.error);
            }
            else
            {
                audioSource.clip = DownloadHandlerAudioClip.GetContent(www);
                if (painelSetupMusica != null) painelSetupMusica.SetActive(false);

                AudioAnalyzer_automatico analisador = FindAnyObjectByType<AudioAnalyzer_automatico>();
                if (analisador != null)
                {
                    analisador.IniciarAnalise();
                }
            }
        }
    }

    public void BotaoProcurarPasta()
    {
        OpenFileName ofn = new OpenFileName();
        ofn.structSize = Marshal.SizeOf(ofn);
        
        // Filtro para aceitar apenas áudio
        ofn.filter = "Arquivos de Áudio\0*.mp3;*.wav;*.ogg\0Todos os Arquivos\0*.*\0";
        ofn.file = new string(new char[256]);
        ofn.maxFile = ofn.file.Length;
        ofn.fileTitle = new string(new char[64]);
        ofn.maxFileTitle = ofn.fileTitle.Length;
        ofn.initialDir = "C:\\";
        ofn.title = "Escolha a Música da Fase";
        ofn.defExt = "mp3";
        
        // Flags de segurança para não travar a Unity
        ofn.flags = 0x00080000 | 0x00001000 | 0x00000800 | 0x00000008; 

        if (WindowFileDialog.GetOpenFileName(ofn))
        {
            string caminhoEscolhido = ofn.file;
            if (!string.IsNullOrEmpty(caminhoEscolhido))
            {
                campoDeTextoCaminho.text = caminhoEscolhido;
                BotaoCarregar(); 
            }
        }
    }
}

// =========================================================
// CLASSES DE COMUNICAÇÃO DIRETA COM O WINDOWS
// =========================================================
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public class OpenFileName
{
    public int structSize = 0;
    public IntPtr dlgOwner = IntPtr.Zero;
    public IntPtr instance = IntPtr.Zero;
    public String filter = null;
    public String customFilter = null;
    public int maxCustFilter = 0;
    public int filterIndex = 0;
    public String file = null;
    public int maxFile = 0;
    public String fileTitle = null;
    public int maxFileTitle = 0;
    public String initialDir = null;
    public String title = null;
    public int flags = 0;
    public short fileOffset = 0;
    public short fileExtension = 0;
    public String defExt = null;
    public IntPtr custData = IntPtr.Zero;
    public IntPtr hook = IntPtr.Zero;
    public String templateName = null;
    public IntPtr reservedPtr = IntPtr.Zero;
    public int reservedInt = 0;
    public int flagsEx = 0;
}

public class WindowFileDialog
{
    [DllImport("Comdlg32.dll", SetLastError = true, ThrowOnUnmappableChar = true, CharSet = CharSet.Auto)]
    public static extern bool GetOpenFileName([In, Out] OpenFileName ofn);
}