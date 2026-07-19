using UnityEngine;
using System.Collections;

public class TremorDeCamera : MonoBehaviour
{
    // Facilita chamar esse script de qualquer lugar do jogo
    public static TremorDeCamera instancia; 
    
    private Vector3 posicaoOriginal;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        // Salva a posição inicial da câmera para ela não sair voando
        posicaoOriginal = transform.localPosition; 
    }

    public void Tremer(float duracao, float magnitude)
    {
        // Para qualquer tremor anterior antes de começar um novo
        StopAllCoroutines(); 
        StartCoroutine(RotinaTremor(duracao, magnitude));
    }

    private IEnumerator RotinaTremor(float duracao, float magnitude)
    {
        float tempoPassado = 0f;

        while (tempoPassado < duracao)
        {
            // Cria posições aleatórias baseadas na força
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(x, y, posicaoOriginal.z);

            // Usa unscaledDeltaTime para a câmera tremer MESMO com o jogo pausado!
            tempoPassado += Time.unscaledDeltaTime; 
            yield return null;
        }

        // Devolve a câmera exatamente para o centro
        transform.localPosition = posicaoOriginal; 
    }
}