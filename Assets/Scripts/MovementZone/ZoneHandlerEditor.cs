using FoxAndChiks.Creatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
	[CustomEditor(typeof(ZoneHandler))]
	public class ZoneHandlerEditor : Editor
	{
		private static string[] typeNames; // Массив имён типов
		private static Dictionary<string, Type> nameToType = new(); // Имя к его типу

		private Type typeOfCreature = typeof(Creature); 
		private string[] addableTypes; // Почему не в виде List<Type>?
		private Dictionary<int, Type> addableIndexToType = new();

		private string dictionaryTitle = "Allowed Creatures";
		private void OnEnable()
		{
			if (typeNames != null && nameToType != null)
				return;
			// Нахождение всех типов, которые наследуются от Creature
			Type[] creatureTypes = Assembly.GetAssembly(typeOfCreature)
				.GetTypes()
				.Where(t => (t.IsClass && t != (typeof(Player)) && !t.IsAbstract && t.IsSubclassOf(typeOfCreature)))
				.ToArray();
			// Получение из creatureTypes названий типов в виде строки
			typeNames = creatureTypes.Select(t => t.Name)
				.OrderBy(t => t)
				.ToArray();
			// Заполнение Dictionary Название типа/Тип
			foreach (var creatureType in creatureTypes)
				nameToType.Add(creatureType.Name, creatureType);
		}
		public override void OnInspectorGUI()
		{
			ZoneHandler zoneHandler = (ZoneHandler)target;
			DrawDefaultInspector();
			// Выводим список типов
			EditorGUILayout.LabelField(dictionaryTitle, EditorStyles.boldLabel);
			var zoneTypes = zoneHandler.AllowedCreatureTypes;
			if (addableTypes == null)
				UpdateAddableTypes(zoneTypes);
			Type typeToDelete = null;
			Type typeToAdd = null;
			foreach (var allowedType in zoneTypes)
			{
				EditorGUILayout.BeginHorizontal();
				// Выпадающий список для выбора типа
				int selectedIndex = EditorGUILayout.Popup(0, addableTypes.Prepend(allowedType.Name).ToArray());
				if (selectedIndex > 0 && selectedIndex <= addableTypes.Length)
				{
					if (nameToType.TryGetValue(addableTypes[selectedIndex - 1], out var selType))
					{
						typeToDelete = allowedType;
						typeToAdd = selType;
					}
				}
				if (GUILayout.Button("Remove", GUILayout.Width(70)))
					typeToDelete = allowedType;
				EditorGUILayout.EndHorizontal();
			}
			if (typeToDelete != null)
			{
				zoneHandler.RemoveAllowedCreatureType(typeToDelete);
				UpdateAddableTypes(zoneHandler.AllowedCreatureTypes);
			}
			if (typeToAdd != null)
			{
				zoneHandler.AddAllowedCreatureType(typeToAdd);
				UpdateAddableTypes(zoneHandler.AllowedCreatureTypes);
			}
			if (zoneTypes.Count < typeNames.Length)
			{
				int selectedIndexToAdd = EditorGUILayout.Popup(-1, addableTypes);
				if (selectedIndexToAdd >= 0 && selectedIndexToAdd < addableTypes.Length)
					if (addableIndexToType.TryGetValue(selectedIndexToAdd, out var type))
					{
						zoneHandler.AddAllowedCreatureType(type);
						UpdateAddableTypes(zoneHandler.AllowedCreatureTypes);
					}
			}
			if (GUI.changed)
				EditorUtility.SetDirty(zoneHandler);
		}
		private void UpdateAddableTypes(HashSet<Type> types)
		{
			addableTypes = typeNames.Except(types.Select(t => t.Name).OrderBy(t => t).ToArray()).ToArray();
			addableIndexToType = new();
			for (int i = 0; i < addableTypes.Length; i++)
				addableIndexToType.Add(i, nameToType[addableTypes[i]]);
		}
	}
}
   
