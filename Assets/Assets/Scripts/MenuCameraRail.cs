using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuCameraRail : MonoBehaviour
{
    [System.Serializable]
    public class Room
    {
        public string name;
        [Range(0f, 1f)] public float doorPos;
        public Transform doorLook;           // rotasinya dipakai sebagai arah kamera
        public CinemachineCamera insideCam;
    }

    public CinemachineSplineDolly dolly;
    public CinemachineCamera loopCam;
    public Room[] rooms;
    public GameObject[] roomPanels;          // urutan sama dengan rooms
    public Selectable[] firstSelected;       // tombol pertama tiap ruangan (untuk gamepad)
    public float moveDuration = 1.5f;
    public float fadeDuration = 0.35f;
    public int startIndex = 0;

    int current = -1;
    bool isMoving;
    CanvasGroup[] groups;

    void Start()
    {
        groups = new CanvasGroup[roomPanels.Length];
        for (int i = 0; i < roomPanels.Length; i++)
        {
            roomPanels[i].SetActive(true);
            var g = roomPanels[i].GetComponent<CanvasGroup>();
            if (g == null) g = roomPanels[i].AddComponent<CanvasGroup>();
            groups[i] = g;
            SetGroup(g, i == startIndex ? 1f : 0f);
        }

        dolly.CameraPosition = rooms[startIndex].doorPos;
        loopCam.transform.rotation = rooms[startIndex].doorLook.rotation;
        current = startIndex;
        SetActiveCam(rooms[startIndex].insideCam);

        var brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain != null) brain.ResetState();

        StartCoroutine(SelectNextFrame(startIndex));
    }

    void Update()
    {
        if (isMoving) return;

        // B (gamepad) atau Esc (keyboard) = kembali ke Home
        if (current > 0)
        {
            bool back =
                (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame) ||
                (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame);
            if (back) { GoTo(0); return; }
        }

        // Kalau pilihan hilang, pilih lagi saat stick / D-Pad digerakkan
        if (current >= 0 && EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == null &&
            Gamepad.current != null)
        {
            var pad = Gamepad.current;
            bool moved = pad.leftStick.ReadValue().sqrMagnitude > 0.25f ||
                         pad.dpad.ReadValue().sqrMagnitude > 0.25f;
            if (moved) Select(current);
        }
    }

    public void GoTo(int index)
    {
        if (isMoving || index == current) return;
        StartCoroutine(Travel(index));
    }

    IEnumerator Travel(int target)
    {
        isMoving = true;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        yield return Fade(groups[current], 0f);

        loopCam.transform.rotation = rooms[current].doorLook.rotation;
        SetActiveCam(loopCam);
        yield return new WaitForSeconds(moveDuration);

        float from = dolly.CameraPosition;
        float to = rooms[target].doorPos;
        float delta = Mathf.Repeat(to - from + 0.5f, 1f) - 0.5f;

        Quaternion rotFrom = loopCam.transform.rotation;
        Quaternion rotTo = rooms[target].doorLook.rotation;

        float dur = moveDuration * Mathf.Max(0.5f, Mathf.Abs(delta) * 4f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = Mathf.SmoothStep(0f, 1f, t);
            dolly.CameraPosition = Mathf.Repeat(from + delta * e, 1f);
            loopCam.transform.rotation = Quaternion.Slerp(rotFrom, rotTo, e);
            yield return null;
        }

        SetActiveCam(rooms[target].insideCam);
        yield return new WaitForSeconds(moveDuration);

        current = target;
        yield return Fade(groups[target], 1f);

        Select(target);
        isMoving = false;
    }

    IEnumerator Fade(CanvasGroup g, float targetAlpha)
    {
        g.interactable = false;
        g.blocksRaycasts = false;

        float start = g.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            g.alpha = Mathf.Lerp(start, targetAlpha, t);
            yield return null;
        }
        SetGroup(g, targetAlpha);
    }

    void SetGroup(CanvasGroup g, float alpha)
    {
        g.alpha = alpha;
        bool visible = alpha > 0.99f;
        g.interactable = visible;
        g.blocksRaycasts = visible;
    }

    IEnumerator SelectNextFrame(int i)
    {
        yield return null;
        Select(i);
    }

    void Select(int i)
    {
        if (EventSystem.current != null && firstSelected != null &&
            i >= 0 && i < firstSelected.Length && firstSelected[i] != null)
            EventSystem.current.SetSelectedGameObject(firstSelected[i].gameObject);
    }

    void SetActiveCam(CinemachineCamera active)
    {
        loopCam.Priority = 0;
        foreach (var r in rooms) r.insideCam.Priority = 0;
        active.Priority = 10;
    }
}