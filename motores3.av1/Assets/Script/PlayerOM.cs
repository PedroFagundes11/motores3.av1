using System;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerOM
{
    private static Dictionary<int, int> starCounts = new Dictionary<int, int>();
    private static Dictionary<int, int> coinCounts = new Dictionary<int, int>();

    // Eventos (Observer)
    public static event Action<int, int> OnStarCountChanged; // (playerID, totalEstrelas)
    public static event Action<int, int> OnCoinCountChanged; // (playerID, totalMoedas)
    public static event Action<int> OnPlayerWon;            // (winnerPlayerID)

    public static void ResetScores()
    {
        starCounts[1] = 0;
        starCounts[2] = 0;
        coinCounts[1] = 0;
        coinCounts[2] = 0;
    }

    // --- LÓGICA DE ESTRELAS (Pontuação / Vitória) ---
    public static void AddStar(int playerID, int amount = 1)
    {
        if (!starCounts.ContainsKey(playerID)) starCounts[playerID] = 0;
        starCounts[playerID] += amount;

        OnStarCountChanged?.Invoke(playerID, starCounts[playerID]);
    }

    public static int GetStars(int playerID)
    {
        return starCounts.ContainsKey(playerID) ? starCounts[playerID] : 0;
    }

    // --- LÓGICA DE MOEDAS (Apenas contagem) ---
    public static void AddCoin(int playerID, int amount = 1)
    {
        if (!coinCounts.ContainsKey(playerID)) coinCounts[playerID] = 0;
        coinCounts[playerID] += amount;

        OnCoinCountChanged?.Invoke(playerID, coinCounts[playerID]);
    }

    public static int GetCoins(int playerID)
    {
        return coinCounts.ContainsKey(playerID) ? coinCounts[playerID] : 0;
    }

    public static void TriggerWin(int playerID)
    {
        OnPlayerWon?.Invoke(playerID);
    }
}