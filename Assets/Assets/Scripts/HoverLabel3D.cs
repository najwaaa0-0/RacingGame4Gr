using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverLabel3D : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public TMP_Text label3D;
    public Color normal = Color.white;
    public Color hover = new Color(1f, 0.6f, 0.1f);

    bool hovered, selected;

    void Start() { Refresh(); }
    void Refresh() { if (label3D) label3D.color = (hovered || selected) ? hover : normal; }

    public void OnPointerEnter(PointerEventData e) { hovered = true;  Refresh(); }
    public void OnPointerExit(PointerEventData e)  { hovered = false; Refresh(); }
    public void OnSelect(BaseEventData e)          { selected = true;  Refresh(); }
    public void OnDeselect(BaseEventData e)        { selected = false; Refresh(); }
}