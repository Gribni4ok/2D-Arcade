using UnityEngine;
public class Raycaster 
{
    public static RaycastHit2D RaycastToPoint(Vector2 startPos, Vector2 targetPos, int layer)
    {
        int layerMask = 1 << layer;
        return Physics2D.Raycast(startPos, (targetPos - startPos).normalized,
            Vector2.Distance(startPos, targetPos), layerMask);
    }
    public static RaycastHit2D RaycastToPoint(Vector2 startPos, Vector2 targetPos, string layerName)
    {
        int layerMask = LayerMask.NameToLayer(layerName);
        return Physics2D.Raycast(startPos, (targetPos - startPos).normalized,
            Vector2.Distance(startPos, targetPos), layerMask);
    }
}
