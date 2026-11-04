using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "GuerraDeRobos/RoboData")]
public class RoboData : ScriptableObject
{
    [Header("Identificação")]
    public string NomeRobo = "Robô Padrão";
    public GameObject PrefabRobo; // O seu único prefab de robô

    [Header("Diferenciação Visual")]
    public float EscalaTamanho = 1.0f; // Altera o tamanho visual (0.8 a 1.3)
    public Material MaterialCorPrimaria;
    public Material MaterialCorSecundaria; // Usado se os dois escolherem o mesmo robô

    [Header("Atributos de Gameplay")]
    public float VelocidadeInicial = 4.0f;
    public float ForcaEmpurraoBase = 12.0f;
    public float RaioEmpurrao = 3.5f; // Distância máxima para atingir o inimigo
    public float TempoCooldownEmpurrao = 3.0f; // Tempo para carregar a barra
}