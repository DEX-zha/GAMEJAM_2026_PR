using UnityEngine;

public class WaterSurfaceScroll : MonoBehaviour
{
    public Vector2 baseSpeed = new Vector2(0.015f, 0.01f);
    public Vector2 detailSpeed = new Vector2(-0.02f, 0.025f);

    Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        mat.SetTextureOffset("_BaseMap", baseSpeed * Time.time);
        mat.SetTextureOffset("_DetailAlbedoMap", detailSpeed * Time.time);
    }
}
