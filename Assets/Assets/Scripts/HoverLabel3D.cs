using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverLabel3D : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text label3D;                       // teks 3D papan (judul (1) dst)
    public Color normal = Color.white;
    public Color hover = new Color(1f, 0.6f, 0.1f); // oranye

    void Start() { if (label3D) label3D.color = normal; }
    public void OnPointerEnter(PointerEventData e) { if (label3D) label3D.color = hover; }
    public void OnPointerExit(PointerEventData e)  { if (label3D) label3D.color = normal; }
}