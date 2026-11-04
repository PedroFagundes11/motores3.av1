using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class VictoryUIController : MonoBehaviour
{
    [Header("Textos de Resultado")]
    public TextMeshProUGUI textoVencedor;
    public TextMeshProUGUI textoRoboVencedor;

    private void Awake()
    {
        // Força o mouse a ficar solto e visível assim que a cena abre
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int vencedorID = PlayerOM.UltimoVencedorID;
        string nomeRobo = PlayerOM.UltimoRoboVencedorNome;

        if (textoVencedor != null)
            textoVencedor.text = $"JOGADOR {vencedorID} VENCEU A PARTIDA!";

        if (textoRoboVencedor != null)
            textoRoboVencedor.text = $"Robô Utilizado: {nomeRobo}";
    }

    private void Update()
    {
        // Garante que nenhum controlador esconda o mouse na tela de vitória
        if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Método do botão
    public void VoltarParaSelecao()
    {
        Debug.Log("<color=green>=== BOTÃO FOI CLICADO COM SUCESSO! ===</color>");

        if (GameManager.Instance != null)
        {
            Debug.Log("[VictoryUI] Invocando GameManager.Instance.ReiniciarPartidaCompleta()");
            GameManager.Instance.ReiniciarPartidaCompleta();
        }
        else
        {
            Debug.LogWarning("[VictoryUI] GameManager.Instance está NULO! Carregando 'SelecaoRobos' diretamente.");
            PlayerOM.ResetScores();
            SceneManager.LoadScene("SelecaoRobos");
        }
    }
}