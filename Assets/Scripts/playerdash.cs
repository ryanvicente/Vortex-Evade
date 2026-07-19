using UnityEngine;

public class PlayerDash : MonoBehaviour
{
    private TrailRenderer tr;

    void Start()
    {
        tr = GetComponent<TrailRenderer>();
        tr.emitting = false; // Começa desligado
    }

    public void IniciarDash()
    {
        tr.emitting = true;
        
        Invoke("PararDash", 0.2f); 
    }

    void PararDash()
    {
        tr.emitting = false;
    }
}