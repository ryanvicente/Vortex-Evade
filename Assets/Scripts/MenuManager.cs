using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Painéis da Interface")]
    public GameObject painelMenu;
    public GameObject painelFases;

    void Start()
    {
        MostrarMenuPrincipal();
    }

    public void MostrarSelecaoDeFases()
    {
        painelMenu.SetActive(false);
        painelFases.SetActive(true);
    }

    public void MostrarMenuPrincipal()
    {
        painelFases.SetActive(false);
        painelMenu.SetActive(true);
    }

    public void CarregarFase(string nomeDaCena)
    {
        SceneManager.LoadScene(nomeDaCena);
    }

    public void BotaoSair() 
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; 
        #else
            Application.Quit(); 
        #endif
    }
}