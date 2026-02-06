using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FoxAndChiks.Creatures.Stats
{
    [CustomEditor(typeof(CreatureStats))]
    public class StatsEditor : Editor
    {
        private List<CreatureStatType> addableTypes = null;
        private string dictionaryTitle = "Creature stats";
        public override void OnInspectorGUI()
        {
            CreatureStats statsHandler = (CreatureStats)target;
            DrawDefaultInspector();
            // Выводим список типов
            EditorGUILayout.LabelField(dictionaryTitle, EditorStyles.boldLabel);
            var creatureStats = statsHandler.GetStatTypes().OrderBy(t => (int)t).ToList();
            if (addableTypes == null)
                UpdateAddableTypes(creatureStats);
            CreatureStatType statToDelete = CreatureStatType.Speed, statToAdd = CreatureStatType.Speed;
            bool isAdding = false, isDeleting = false;
            foreach (var stat in creatureStats)
            {
                EditorGUILayout.BeginHorizontal();
                // Выпадающий список для выбора типа
                int selectedIndex = EditorGUILayout.Popup(0, addableTypes.Prepend(stat).Select(t => t.ToString()).ToArray());
                if (selectedIndex > 0 && selectedIndex <= addableTypes.Count)
                {
                    isAdding = true;
                    isDeleting = true;
                    statToDelete = stat;
                    statToAdd = addableTypes[selectedIndex - 1];
                }
                statsHandler.GetStatValue(stat, out float statValue);
                float newStatValue = EditorGUILayout.FloatField(statValue);
                if (newStatValue != statValue)
                    statsHandler.UpdateStat(stat, newStatValue);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                {
                    isDeleting = true;
                    statToDelete = stat;
                }
                EditorGUILayout.EndHorizontal();
            }
            if (isDeleting)
            {
                statsHandler.RemoveStat(statToDelete);
                UpdateAddableTypes(statsHandler.GetStatTypes());
            }
            if (isAdding)
            {
                statsHandler.AddStat(statToAdd);
                UpdateAddableTypes(statsHandler.GetStatTypes());
            }
            if (addableTypes.Count > 0)
            {
                int selectedIndexToAdd = EditorGUILayout.Popup(-1, addableTypes.Select(t => t.ToString()).ToArray());
                if (selectedIndexToAdd >= 0 && selectedIndexToAdd < addableTypes.Count)
                {
                    statsHandler.AddStat(addableTypes[selectedIndexToAdd]);
                    UpdateAddableTypes(statsHandler.GetStatTypes());
                }
            }
            if (GUI.changed)
                EditorUtility.SetDirty(statsHandler);
        }
        private void UpdateAddableTypes(List<CreatureStatType> types)
        {
            addableTypes = Enum.GetValues(typeof(CreatureStatType)).Cast<CreatureStatType>().Except(types).ToList();
        }
    }
}