using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
    public class MultipleTriangleZone : Zone
    {
        [SerializeField]
        private List<TriangleZone> triangles = new();
        private void Awake()
        {
            float sumArea = 0;
            foreach (var tri in triangles)
            {
                tri.Initialize();
                sumArea += tri.Area;
            }
            foreach (var tri in triangles)
                tri.OccupiedZone = tri.Area / sumArea * 100;
        }
        private TriangleZone GetRandomTriangle()
        {
            float rand = Random.Range(0, 100);
            float cumulativeProbability = 0f;
            // Складываем вероятности до получения значение, которое больше либо равно случайному числу
            foreach (var tri in triangles)
            {
                cumulativeProbability += tri.OccupiedZone;
                if (rand <= cumulativeProbability)
                    return tri;
            }
            return null;
        }
        public override Vector2 GetRandomPoint()
        {
            TriangleZone tri = GetRandomTriangle();
            if (tri)
                return tri.GetRandomPoint();
            else
                return Vector2.zero;
        }
    }
}
