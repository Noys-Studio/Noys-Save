using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;

namespace Noys.Save
{
    public class DataPersistenceManager : MonoBehaviour
    {
        [Header("File Storage Config")]
        [SerializeField] private string _fileName = "dt.ns";

        [SerializeField] private bool _useEncryption = true;

        private GameData _gameData;
        private List<IDataPersistence> _dataPersistenceObjects;
        private FileDataHandler _fileDataHandler;

        public static DataPersistenceManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("Found more than one Data Persistence Manager in the scene.");
            }

            Instance = this;
            DontDestroyOnLoad(Instance);
        }

        private void Start()
        {
            _fileDataHandler = new FileDataHandler(Application.persistentDataPath, _fileName, _useEncryption);
            _dataPersistenceObjects = FindAllDataPersistenceObjects();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }

        public void NewGame()
        {
            _gameData = new GameData();
        }

        [Button("Load Data")]
        public void LoadGame()
        {
            //_gameData = _fileDataHandler.Load();

            //if (_gameData == null)
            //{
            //    Debug.Log("No data was found. Initializing data to defaults.");
            //    NewGame();
            //}

            //foreach(IDataPersistence idp in _dataPersistenceObjects)
            //{
            //    idp.LoadData(_gameData);
            //}
        }

        [Button("Save Data")]
        public void SaveGame()
        {
            if (_gameData == null)
            {
                Debug.Log("No GameData was found.");
                return;
            }

            foreach (IDataPersistence idp in _dataPersistenceObjects)
            {
                idp.SaveData(_gameData);
            }

            //_fileDataHandler.Save(_gameData);
        }

        private List<IDataPersistence> FindAllDataPersistenceObjects()
        {
            IEnumerable<IDataPersistence> dataPersistenceObjects = FindObjectsOfType<MonoBehaviour>().
                OfType<IDataPersistence>();

            return new List<IDataPersistence>(dataPersistenceObjects);
        }
    }
}
