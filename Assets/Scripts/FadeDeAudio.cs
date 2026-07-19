using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class FadeDeAudio : MonoBehaviour
{
    [Header("Configurações do Fade")]
    [Tooltip("Tempo em segundos que o fade in vai durar")]
    public float tempoDeFade = 2f; 
    
    [Tooltip("O volume máximo que a música deve atingir (ex: 0.5)")]
    [Range(0f, 1f)]
    public float volumeMaximo = 0.5f; 

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Desliga o loop automático por código por segurança
        audioSource.loop = false; 
        
        TocarComFade();
    }

    void Update()
    {
        // Se a música parar reinicia o processo.
        if (!audioSource.isPlaying)
        {
            TocarComFade();
        }
    }

    private void TocarComFade()
    {
        audioSource.volume = 0f; 
        audioSource.Play(); 
        
        // Se já existir um fade acontecendo, interrompe para não dar conflito
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        
        // Inicia o novo fade
        fadeCoroutine = StartCoroutine(FazerFadeIn());
    }

    private IEnumerator FazerFadeIn()
    {
        float tempoDecorrido = 0f;

        while (tempoDecorrido < tempoDeFade)
        {
            tempoDecorrido += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, volumeMaximo, tempoDecorrido / tempoDeFade);
            yield return null; 
        }

        audioSource.volume = volumeMaximo; 
    }
}