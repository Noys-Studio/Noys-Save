using Noys.Save;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Noys.Save
{
    public class CollectionEnumTypeWindow : EditorWindow
    {
        private string _newCollectionName;

        [MenuItem("Noys/NoysSave/CollectionEnumType/Create New")]
        public static void ShowWindow()
        {
            GetWindow(typeof(CollectionEnumTypeWindow));
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Choose a name for your collection");
            _newCollectionName = EditorGUILayout.TextField(_newCollectionName);

            if (GUILayout.Button("Create new Collection"))
            {
                CreateNewCollectionEnumType();
            }
        }

        private void CreateNewCollectionEnumType()
        {
            CollectionEnumType collectionEnumType = CreateInstance<CollectionEnumType>();
            string assetPath = $"Assets/Resources/NoysSave/CollectionEnumTypes/{_newCollectionName}.asset";
            string directoryPath = Path.GetDirectoryName(assetPath);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Debug.Log($"Directory created: {directoryPath}");
            }

            AssetDatabase.CreateAsset(collectionEnumType, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}
