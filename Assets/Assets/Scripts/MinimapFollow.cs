using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        if (player == null) return;

        // Kamera mengikuti posisi X dan Z player, namun Y (ketinggian) tetap konstan
        Vector3 newPosition = player.position;
        newPosition.y = transform.position.y;
        transform.position = newPosition;

        // (Opsional) Jika ingin minimap berputar mengikuti arah hadap mobil:
        // transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
    }
}