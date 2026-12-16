using UnityEngine;

public class FallRespawn : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        TryRespawn(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryRespawn(collision.gameObject);
    }

    private void TryRespawn(GameObject obj)
    {
        // Ищем скрипт PlayerControls на объекте или его родителе
        PlayerControls player = obj.GetComponentInParent<PlayerControls>();

        if (player != null)
        {
            if (respawnPoint == null)
            {
                Debug.LogError("Не назначен Respawn Point в инспекторе DeathZone!");
                return;
            }

            player.TeleportTo(respawnPoint.position, respawnPoint.rotation);
            Debug.Log("Игрок успешно телепортирован!");
        }
    }
}


