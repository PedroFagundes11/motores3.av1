using UnityEngine;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab;

    [Header("Motion Settings")]
    public float rotationSpeed = 100f;
    public float bobbingAmount = 0.1f;
    public float bobbingSpeed = 1f;

    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        // Tenta obter o componente do jogador para saber qual Player pegou a estrela
        if (other.TryGetComponent<StarterAssets.ThirdPersonController>(out var player))
        {
            // 1. Envia a pontuação da estrela para o PlayerOM usando o ID do jogador
            PlayerOM.AddCoin(player.PlayerID); // Se renomeou o método no PlayerOM, use AddStar(player.PlayerID)

            // 2. Instancia o efeito de partículas
            if (particleEffectPrefab != null)
            {
                Instantiate(particleEffectPrefab, transform.position, Quaternion.identity);
            }

            // 3. Destrói a estrela
            Destroy(gameObject);
        }
    }
}