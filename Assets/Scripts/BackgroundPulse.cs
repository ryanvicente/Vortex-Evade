using UnityEngine;

public class BackgroundPulse : MonoBehaviour
{
    [Header("Configurações de Cor")]
    public Color baseColor = Color.black;
    
    [Tooltip("A cor que o fundo pisca na batida da música (ex: um rosa ou azul bem escuro)")]
    public Color flashColor = new Color(0.15f, 0f, 0.15f); // Padrão: um roxo/rosa bem escuro
    
    [Tooltip("Velocidade que o fundo demora para voltar a ficar preto")]
    public float returnSpeed = 5f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.backgroundColor = baseColor;
    }

    void Update()
    {
        // A cada frame, a câmera tenta voltar suavemente para a cor preta base
        cam.backgroundColor = Color.Lerp(cam.backgroundColor, baseColor, Time.deltaTime * returnSpeed);
    }

    public void Pulse()
    {
        cam.backgroundColor = flashColor;
    }
}