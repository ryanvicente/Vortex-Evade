using UnityEngine;

public class BackgroundPulse : MonoBehaviour
{
    [Header("Configurações da Respiração")]
    public Color baseColor = Color.black;
    public Color glowColor = new Color(0.1f, 0f, 0.1f); // Cor do brilho
    
    [Tooltip("Velocidade da respiração")]
    public float speed = 2f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;
        
        // Interpola suavemente entre a cor base e a cor de brilho
        cam.backgroundColor = Color.Lerp(baseColor, glowColor, t * 0.8f); // 0.5f limita a intensidade para não piscar forte
    }

    public void Pulse() { } 
}