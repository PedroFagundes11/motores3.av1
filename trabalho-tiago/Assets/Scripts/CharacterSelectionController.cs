using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelectionController : MonoBehaviour
{
    [Header("Lista dos 5 Assets RoboData")]
    public List<RoboData> listaRobos;

    [Header("UI Jogador 1")]
    public TextMeshProUGUI textoNomeP1;
    public TextMeshProUGUI textoStatsP1;
    public TextMeshProUGUI textoStatusConfirmacaoP1;

    [Header("UI Jogador 2")]
    public TextMeshProUGUI textoNomeP2;
    public TextMeshProUGUI textoStatsP2;
    public TextMeshProUGUI textoStatusConfirmacaoP2;

    private int _indexP1 = 0;
    private int _indexP2 = 0;
    private bool _p1Confirmou = false;
    private bool _p2Confirmou = false;

    private void Start()
    {
        AtualizarUIP1();
        AtualizarUIP2();
    }

    // --- BOTOES DO JOGADOR 1 ---
    public void ProximoRoboP1()
    {
        if (_p1Confirmou || listaRobos.Count == 0) return;
        _indexP1 = (_indexP1 + 1) % listaRobos.Count;
        AtualizarUIP1();
    }

    public void AnteriorRoboP1()
    {
        if (_p1Confirmou || listaRobos.Count == 0) return;
        _indexP1 = (_indexP1 - 1 + listaRobos.Count) % listaRobos.Count;
        AtualizarUIP1();
    }

    public void ConfirmarP1()
    {
        _p1Confirmou = !_p1Confirmou;
        if (textoStatusConfirmacaoP1 != null)
            textoStatusConfirmacaoP1.text = _p1Confirmou ? "<color=green>PRONTO!</color>" : "Escolhendo...";
        ChecarInicioDePartida();
    }

    // --- BOTOES DO JOGADOR 2 ---
    public void ProximoRoboP2()
    {
        if (_p2Confirmou || listaRobos.Count == 0) return;
        _indexP2 = (_indexP2 + 1) % listaRobos.Count;
        AtualizarUIP2();
    }

    public void AnteriorRoboP2()
    {
        if (_p2Confirmou || listaRobos.Count == 0) return;
        _indexP2 = (_indexP2 - 1 + listaRobos.Count) % listaRobos.Count;
        AtualizarUIP2();
    }

    public void ConfirmarP2()
    {
        _p2Confirmou = !_p2Confirmou;
        if (textoStatusConfirmacaoP2 != null)
            textoStatusConfirmacaoP2.text = _p2Confirmou ? "<color=green>PRONTO!</color>" : "Escolhendo...";
        ChecarInicioDePartida();
    }

    private void AtualizarUIP1()
    {
        if (listaRobos.Count == 0) return;
        RoboData robo = listaRobos[_indexP1];
        if (textoNomeP1 != null) textoNomeP1.text = robo.NomeRobo;
        if (textoStatsP1 != null)
            textoStatsP1.text = $"Velocidade: {robo.VelocidadeInicial}\nForça: {robo.ForcaEmpurraoBase}\nAlcance: {robo.RaioEmpurrao}";
    }

    private void AtualizarUIP2()
    {
        if (listaRobos.Count == 0) return;
        RoboData robo = listaRobos[_indexP2];
        if (textoNomeP2 != null) textoNomeP2.text = robo.NomeRobo;
        if (textoStatsP2 != null)
            textoStatsP2.text = $"Velocidade: {robo.VelocidadeInicial}\nForça: {robo.ForcaEmpurraoBase}\nAlcance: {robo.RaioEmpurrao}";
    }

    private void ChecarInicioDePartida()
    {
        if (_p1Confirmou && _p2Confirmou)
        {
            PlayerOM.ResetGameData();
            PlayerOM.RoboP1 = listaRobos[_indexP1];
            PlayerOM.RoboP2 = listaRobos[_indexP2];

            // Troca automática para cor secundaria se escolherem o mesmo robô
            if (_indexP1 == _indexP2)
            {
                PlayerOM.P2UsarCorSecundaria = true;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.CarregarJogo();
            }
        }
    }
}