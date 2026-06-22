using UnityEngine;

public class AudioAnalyzer : MonoBehaviour
{
    public AudioSource audioSource;
    public BackgroundPulse bgPulse;

    [Header("Configurações de Sensibilidade")]
    public float threshold = 0.5f; // Volume mínimo para considerar uma batida
    public int frequencyBand = 0;  // 0 é o grave (bumbo), 1-3 são médios, 4+ são agudos

    private float[] spectrum = new float[512];
    private float lastLevel;

    void Update()
    {
        if (audioSource.isPlaying)
        {
            //Captura os dados da música em tempo real
            audioSource.GetSpectrumData(spectrum, 0, FFTWindow.Blackman);

            //Analisa a banda de frequência escolhida (Grave/Bass)
            float currentLevel = spectrum[frequencyBand] * 100f; // Multiplicamos para facilitar a leitura

            //Detecção de Pico (Beat Detection)
            // Se o som atual for maior que o limite e maior que o som do frame passado
            if (currentLevel > threshold && currentLevel > lastLevel)
            {
                // DISPARA O PULSO NO FUNDO!
                if (bgPulse != null) bgPulse.Pulse();
            }

            lastLevel = currentLevel;
        }
    }
}