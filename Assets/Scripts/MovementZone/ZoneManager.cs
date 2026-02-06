using FoxAndChiks.Constants;
using FoxAndChiks.Creatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
    public class ZoneManager : MonoBehaviour
    {
        public static ZoneManager Instance { get; private set; }

        private Dictionary<Type, List<Zone>> zonePermissions = new();
        private Type basePermissionType = typeof(Creature);
        void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            InitZone();
        }
        private void InitZone()
        {
            //«аполн€ем коллекцию всеми типами, наследуемыми от Creature
            foreach (var type in Assembly.GetAssembly(basePermissionType)
                .GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(basePermissionType)))
            {
                zonePermissions.Add(type, new List<Zone>());
            }
            var zoneObjs = GameObject.FindGameObjectsWithTag(ConstTags.ZONE_TAG);
            foreach (var zoneObj in zoneObjs)
            {
                if (zoneObj.TryGetComponent<Zone>(out var zone))
                {
                    //≈сли есть контроллер, то провер€ем доступность зоны через него
                    if (zoneObj.TryGetComponent<ZoneHandler>(out var zoneController))
                    {
                        foreach (var type in zoneController.AllowedCreatureTypes)
                        {
                            zonePermissions[type].Add(zone);
                        }
                    }
                    //»наче считаем зону доступной дл€ всех
                    else
                    {
                        foreach (var permission in zonePermissions)
                        {
                            permission.Value.Add(zone);
                        }
                    }
                }
            }
        }
        public Zone GetRandomZone(Type creatureType)
        {
            if (!zonePermissions.ContainsKey(creatureType)) return null;
            List<Zone> temp = zonePermissions[creatureType];
            if (temp == null || temp.Count == 0) return null;
            int rand = UnityEngine.Random.Range(0, zonePermissions[creatureType].Count);

            return temp[rand];
        }
    }
}