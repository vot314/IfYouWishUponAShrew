using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DropShadow : MonoBehaviour
{
    public Vector2 offset = new Vector2(0.05f, -0.05f);
    public Color shadowColor = new Color(0f, 0f, 0f, 0.7f);
    public Material shadowMaterial; // Optional: assign a solid-color unlit material

    private SpriteRenderer parentRenderer;
    private SpriteRenderer shadowRenderer;
    private Transform shadowTransform;

    void Start()
    {
        parentRenderer = GetComponent<SpriteRenderer>();

        GameObject shadowObj = new GameObject("DropShadow");
        shadowTransform = shadowObj.transform;
        shadowTransform.SetParent(transform);
        shadowTransform.localScale = Vector3.one;

        shadowRenderer = shadowObj.AddComponent<SpriteRenderer>();
        shadowRenderer.color = shadowColor;

        if (shadowMaterial != null)
        {
            shadowRenderer.material = shadowMaterial;
        }
    }

    void LateUpdate()
    {
        // Keep the offset consistent in world space even if the parent rotates
        shadowTransform.position = transform.position + (Vector3)offset;
        shadowTransform.rotation = transform.rotation;

        // Sync sprite animation frames and sorting order
        shadowRenderer.sprite = parentRenderer.sprite;
        shadowRenderer.flipX = parentRenderer.flipX;
        shadowRenderer.flipY = parentRenderer.flipY;
        shadowRenderer.sortingLayerID = parentRenderer.sortingLayerID;
        shadowRenderer.sortingOrder = parentRenderer.sortingOrder - 1;
    }
}
