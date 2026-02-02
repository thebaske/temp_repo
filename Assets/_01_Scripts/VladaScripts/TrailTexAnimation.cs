using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class TrailTexAnimation : MonoBehaviour
{
    public enum ScrollAxis { X, Y }  // Pravac scroll-a
    public ScrollAxis axis = ScrollAxis.Y;

    public float speed = 1f;
    public bool invertDirection = false;

    private Material trailMaterial;
    private Vector2 offset;

    void Start()
    {
        // Kreiramo instancu materijala da ne promenimo shared material
        trailMaterial = GetComponent<TrailRenderer>().material;
        offset = trailMaterial.GetTextureOffset("_BaseMap");
    }

    void Update()
    {
        float dir = invertDirection ? -1f : 1f;

        if (axis == ScrollAxis.Y)
        {
            offset.y += speed * Time.deltaTime * dir;
            offset.y = Mathf.Repeat(offset.y, 1f);
        }
        else
        {
            offset.x += speed * Time.deltaTime * dir;
            offset.x = Mathf.Repeat(offset.x, 1f);
        }

        trailMaterial.SetTextureOffset("_BaseMap", offset);
    }
}
