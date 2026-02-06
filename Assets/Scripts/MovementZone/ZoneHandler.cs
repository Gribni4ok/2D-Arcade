using System;
using System.Collections.Generic;
using UnityEngine;

    public class ZoneHandler : MonoBehaviour
    {
        public HashSet<Type> AllowedCreatureTypes
        {
            get
            {
                if (allowedCreatureTypes == null)
                {
                    allowedCreatureTypes = new();
                    foreach (var type in allowedCreatureTypesBuffer)
                    {
                        allowedCreatureTypes.Add(Type.GetType(type));
                    }
                }
                return allowedCreatureTypes;
            }
        }
        [SerializeField]
        private HashSet<Type> allowedCreatureTypes;
        [SerializeField]
        [HideInInspector]
        private List<string> allowedCreatureTypesBuffer = new();
        public void AddAllowedCreatureType(Type type)
        {
            if (allowedCreatureTypes.Contains(type)) return;
            allowedCreatureTypes.Add(type);
            allowedCreatureTypesBuffer.Add(type.FullName);
        }
        public void RemoveAllowedCreatureType(Type type)
        {
            if (!allowedCreatureTypes.Contains(type)) return;
            allowedCreatureTypes.Remove(type);
            allowedCreatureTypesBuffer.Remove(type.FullName);
        }
    }