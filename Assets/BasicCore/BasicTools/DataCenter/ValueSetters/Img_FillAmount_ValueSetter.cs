using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class Img_FillAmount_ValueSetter : MonoBehaviour
{
    [SerializeField] private RectTransform rect;
    [SerializeField] private Image slider;

    public void SetValue(float value)
    {
        slider.fillAmount = Mathf.Clamp(value, 0f, 1f);
        // if (slider.fillAmount > 0.95f)
        // {
        //     float localScale = rect.localScale.x;
        //     rect.DOPunchScale(new Vector3(localScale, localScale, localScale) * 0.06f, 0.3f).OnComplete(() =>
        //     {
        //         rect.localScale = new Vector3(localScale, localScale, localScale);
        //     });
        // }
    }
}
