using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class MenuCameraRail : MonoBehaviour
{
    [System.Serializable]
    public class Room
    {
        public string name;
        [Range(0f, 1f)] public float doorPos;   // posisi di spline (depan pintu)
        public Transform doorLook;              // titik yang dilihat saat di jalur
        public CinemachineCamera insideCam;     // kamera di dalam ruangan
    }

    public CinemachineSplineDolly dolly;
    public CinemachineCamera loopCam;
    public Transform lookTarget;
    public Room[] rooms;
    public GameObject[] roomPanels;   // panel UI tiap ruangan (urutan sama dengan rooms)
    public float moveDuration = 1.5f;
    public int startIndex = 0;

    int current = -1;
    bool isMoving;

    void Start()
    {
        dolly.CameraPosition = rooms[startIndex].doorPos;
        lookTarget.position = rooms[startIndex].doorLook.position;
        current = startIndex;
        SetActiveCam(rooms[startIndex].insideCam);
        ShowPanel(startIndex);
    }

    // Dipanggil dari tombol UI
    public void GoTo(int index)
    {
        if (isMoving || index == current) return;
        StartCoroutine(Travel(index));
    }

    IEnumerator Travel(int target)
    {
        isMoving = true;
        ShowPanel(-1);                       // sembunyikan semua UI

        // 1. Keluar ruangan -> kamera loop
        SetActiveCam(loopCam);
        yield return new WaitForSeconds(moveDuration);

        // 2. Jalan di rel (arah terpendek)
        float from = dolly.CameraPosition;
        float to = rooms[target].doorPos;
        float delta = Mathf.Repeat(to - from + 0.5f, 1f) - 0.5f;

        Vector3 lookFrom = lookTarget.position;
        Vector3 lookTo = rooms[target].doorLook.position;

        float dur = moveDuration * Mathf.Max(0.5f, Mathf.Abs(delta) * 4f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = Mathf.SmoothStep(0f, 1f, t);
            dolly.CameraPosition = Mathf.Repeat(from + delta * e, 1f);
            lookTarget.position = Vector3.Lerp(lookFrom, lookTo, e);
            yield return null;
        }

        // 3. Masuk ruangan tujuan
        SetActiveCam(rooms[target].insideCam);
        yield return new WaitForSeconds(moveDuration);

        current = target;
        ShowPanel(target);                   // munculkan UI ruangan
        isMoving = false;
    }

    void SetActiveCam(CinemachineCamera active)
    {
        loopCam.Priority = 0;
        foreach (var r in rooms) r.insideCam.Priority = 0;
        active.Priority = 10;
    }

    void ShowPanel(int index)
    {
        for (int i = 0; i < roomPanels.Length; i++)
            roomPanels[i].SetActive(i == index);
    }
}