using Newtonsoft.Json;
using System;
using System.IO;
using UnityEngine;

namespace FoxAndChiks.DataManagament
{
    public class FileDataHandler
    {
        public string FileDirPath { get; private set; } = "";
        public string FileName { get; private set; } = "";
        public FileDataHandler(string fileDir, string fileName)
        {
            FileDirPath = fileDir;
            this.FileName = fileName;
        }
        // Создаём (при отсутствии) или перезаписываем файл сохранения
        public void Save(GameData gameData)
        {
            string fullPath = Path.Combine(FileDirPath, FileName);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                string dataToWrite = JsonConvert.SerializeObject(gameData);
                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.WriteLine(dataToWrite);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Ошибка при сохранении файла по пути: (" + fullPath + ") " + e.Message);
            }

        }
        // Считываем GameData из файла сохранения
        public GameData Load()
        {
            string fullPath = Path.Combine(FileDirPath, FileName);
            GameData data = null;
            if (!File.Exists(fullPath))
            {
                return null;
            }
            try
            {
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }
                data = JsonConvert.DeserializeObject<GameData>(dataToLoad);
            }
            catch (Exception e)
            {
                Debug.LogError("Ошибка при чтении файла по пути: (" + fullPath + ") " + e.Message);
                return null;
            }
            return data;
        }
    }
}