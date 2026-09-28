using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Ugui : MonoBehaviour
{
    public static Ugui Instance { get; private set; }

    [Header("Contadores de Estrelas (Vitória)")]
    public TextMeshProUGUI p1StarText;
    public TextMeshProUGUI p2StarText;

    [Header("Contadores de Moedas (Apenas Exibição)")]
    public TextMeshProUGUI p1CoinText;
    public TextMeshProUGUI p2CoinText;

    [Header("Painel de Vitória")]
    public GameObject winnerPanel;
    public TextMeshProUGUI winnerText;
    public Button restartButton;

    [Header("Regra de Vitória")]
    [Tooltip("Meta de estrelas para vencer")]
    public int targetScore = 10;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (winnerPanel != null) winnerPanel.SetActive(false);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartButtonClicked);
    }

    private void OnEnable()
    {
        PlayerOM.OnStarCountChanged += AtualizarTextoEstrelas;
        PlayerOM.OnCoinCountChanged += AtualizarTextoMoedas;
        PlayerOM.OnPlayerWon += ExibirVencedor;
    }

    private void OnDisable()
    {
        PlayerOM.OnStarCountChanged -= AtualizarTextoEstrelas;
        PlayerOM.OnCoinCountChanged -= AtualizarTextoMoedas;
        PlayerOM.OnPlayerWon -= ExibirVencedor;
    }

    private void Start()
    {
        AtualizarTextoEstrelas(1, PlayerOM.GetStars(1));
        AtualizarTextoEstrelas(2, PlayerOM.GetStars(2));
        AtualizarTextoMoedas(1, PlayerOM.GetCoins(1));
        AtualizarTextoMoedas(2, PlayerOM.GetCoins(2));
    }

    private void AtualizarTextoEstrelas(int playerID, int totalEstrelas)
    {
        if (playerID == 1 && p1StarText != null)
            p1StarText.text = $"P1 Estrelas: {totalEstrelas}";
        else if (playerID == 2 && p2StarText != null)
            p2StarText.text = $"P2 Estrelas: {totalEstrelas}";

        // Apenas estrelas verificam a regra de vitória
        if (targetScore > 0 && totalEstrelas >= targetScore)
        {
            PlayerOM.TriggerWin(playerID);
        }
    }

    private void AtualizarTextoMoedas(int playerID, int totalMoedas)
    {
        if (playerID == 1 && p1CoinText != null)
            p1CoinText.text = $"P1 Moedas: {totalMoedas}";
        else if (playerID == 2 && p2CoinText != null)
            p2CoinText.text = $"P2 Moedas: {totalMoedas}";
    }

    public void ExibirVencedor(int winnerPlayerID)
    {
        if (winnerPanel != null) winnerPanel.SetActive(true);
        if (winnerText != null) winnerText.text = $"JOGADOR {winnerPlayerID} VENCEU!";

        Time.timeScale = 0f;
    }

    private void OnRestartButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReiniciarPartida();
        }
    }
}