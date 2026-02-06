using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
    public class TriangleZone : Zone
    {
        private bool isAwakaned = false;
        [SerializeField]
        private Transform[] trianglePoints;
        private LineRenderer lineRenderer;
        public float Area { get; private set; } //Площадь треугольника
        public float OccupiedZone { get; set; } //Процент от общей зоны 

        private void Awake()
        {
            if (isAwakaned) return;
            if (trianglePoints == null || trianglePoints.Length != 3)
                CustomDebugger.LogError("Неверное количество точек треугольной зоны", gameObject);
            lineRenderer = GetComponent<LineRenderer>();
            isAwakaned = true;
        }
        private void Update()
        {
            //DrawLines();
        }
        public void DrawLines()
        {
            Awake();
            lineRenderer.positionCount = trianglePoints.Length;
            for (var i = 0; i < trianglePoints.Length; ++i)
                lineRenderer.SetPosition(i, trianglePoints[i].position);
        }
        public void Initialize()
        {
            CalculateArea();
        }
        public override Vector2 GetRandomPoint()
        {
            float r1 = Random.Range(0f, 1f);
            float r2 = Random.Range(0f, 1f);
            Vector2 randPos = (1 - Mathf.Sqrt(r1)) * trianglePoints[0].position
                + (Mathf.Sqrt(r1) * (1 - r2) * trianglePoints[1].position) + r2 * Mathf.Sqrt(r1) * trianglePoints[2].position;
            return randPos;
        }
        private void CalculateArea()
        {
            float sideA = Vector2.Distance(trianglePoints[0].position, trianglePoints[1].position);
            float sideB = Vector2.Distance(trianglePoints[1].position, trianglePoints[2].position);
            float sideC = Vector2.Distance(trianglePoints[2].position, trianglePoints[0].position);
            float s = (sideA + sideB + sideC) / 2;
            Area = Mathf.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
        }

    }
}