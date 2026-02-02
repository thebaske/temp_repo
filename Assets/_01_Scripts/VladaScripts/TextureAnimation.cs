using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class TextureAnimation : MonoBehaviour
{
    public float speed = 1f;
    public bool invertDirection = false;

    private Material material;
    private Vector2 offset;

    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        offset = material.GetTextureOffset("_BaseMap");
    }

    void Update()
    {
        float dir = invertDirection ? -1f : 1f;
        offset.y += speed * Time.deltaTime * dir;
        offset.y = Mathf.Repeat(offset.y, 1f);

        material.SetTextureOffset("_BaseMap", offset);
    }
}
