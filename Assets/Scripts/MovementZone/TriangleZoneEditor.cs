using UnityEditor;

namespace FoxAndChiks.Level.MovementZone
{
    [CustomEditor(typeof(TriangleZone))]
    public class TriangleZoneEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var script = target as TriangleZone;
            //script.DrawLines();
        }
    }
}
