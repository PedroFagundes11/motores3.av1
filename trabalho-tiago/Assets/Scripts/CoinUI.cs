using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Ugui: MonoBehaviour
{
    [Header("Placar Centralizado")]
    public TextMeshProUGUI textoPlacarCentral;

    [Header("Barras de Cooldown (Sliders)")]
    public Slider sliderCooldownP1;
    public Slider sliderCooldownP2;

    [Header("Barras de Cooldown (Image Fill - Opcional)")]
    public Image barraCooldownP1;
    public Image barraCooldownP2;

    private void OnEnable()
    {
        PlayerOM.OnScoreUpdated += AtualizarPlacar;
        PlayerOM.OnCooldownUpdated += AtualizarCooldown;
    }

    private void OnDisable()
    {
        PlayerOM.OnScoreUpdated -= AtualizarPlacar;
        PlayerOM.OnCooldownUpdated -= AtualizarCooldown;
    }

    private void Start()
    {
        AtualizarPlacar();
    }

    public void AtualizarPlacar()
    {
        if (textoPlacarCentral != null)
        {
            textoPlacarCentral.text = $"ROUNDS: P1 {PlayerOM.P1RoundsVencidos} x {PlayerOM.P2RoundsVencidos} P2\n" +
                                     $"PONTOS: P1 {PlayerOM.P1PontosRound} x {PlayerOM.P2PontosRound} P2";
        }
    }

    private void AtualizarCooldown(int playerID, float progresso)
    {
        if (playerID == 1)
        {
            if (sliderCooldownP1 != null) sliderCooldownP1.value = progresso;
            if (barraCooldownP1 != null) barraCooldownP1.fillAmount = progresso;
        }
        else if (playerID == 2)
        {
            if (sliderCooldownP2 != null) sliderCooldownP2.value = progresso;
            if (barraCooldownP2 != null) barraCooldownP2.fillAmount = progresso;
        }
    }
}