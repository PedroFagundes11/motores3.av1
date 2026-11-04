using UnityEngine;
using StarterAssets;

public class Moeda : MonoBehaviour
{
    [Header("Configurações")]
    public float VelocidadeRotacao = 100f;
    public int ValorMoeda = 1;

    private void Update()
    {
        transform.Rotate(Vector3.up * (VelocidadeRotacao * Time.deltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        ThirdPersonController player = other.GetComponentInParent<ThirdPersonController>();

        if (player != null)
        {
            PlayerOM.AddCoin(player.PlayerID, ValorMoeda);
            player.AplicarBonusVelocidadeMoeda();
            Destroy(gameObject);
        }
    }
}