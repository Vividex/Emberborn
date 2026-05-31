using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public sealed class CameraConfiner : MonoBehaviour
{
    public PolygonCollider2D BoundingShape => GetComponent<PolygonCollider2D>();
}
