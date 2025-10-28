using UnityEngine;
using UnityEditor;
using System.IO;

public class MusicOrganizer : LevelEditorWindow
{
    [MenuItem("Tools/Music Organizer")]
    public static void ShowWindow()
    {
        GetWindow<MusicOrganizer>("Music Organizer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Organize Music Files for Rhythm Game", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        GUILayout.Label("Este utilitário ajuda a organizar suas músicas na pasta Resources:");
        
        if (GUILayout.Button("1. Criar Estrutura de Pastas"))
        {
            CreateFolderStructure();
        }
        
        if (GUILayout.Button("2. Mover Músicas para Resources"))
        {
            MoveMusicToResources();
        }
        
        if (GUILayout.Button("3. Verificar Músicas em Resources"))
        {
            CheckMusicInResources();
        }
        
        GUILayout.Space(20);
        GUILayout.Label("Instruções:", EditorStyles.boldLabel);
        GUILayout.Label("• As músicas devem estar na pasta Resources");
        GUILayout.Label("• Use o botão 2 para mover automaticamente");
        GUILayout.Label("• Use o botão 3 para verificar se estão carregando");
        GUILayout.Label("• No Level Editor, selecione a música do dropdown");
        
        GUILayout.Space(10);
        GUILayout.Label("Estrutura recomendada:");
        GUILayout.Label("Assets/Resources/Music/minha_musica.mp3");
        GUILayout.Label("Assets/StreamingAssets/mapa.json");
    }

    private void CreateFolderStructure()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }
        
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Music"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Music");
        }
        
        if (!AssetDatabase.IsValidFolder("Assets/StreamingAssets"))
        {
            AssetDatabase.CreateFolder("Assets", "StreamingAssets");
        }
        
        AssetDatabase.Refresh();
    }

    private void MoveMusicToResources()
    {
        string path = EditorUtility.OpenFilePanel("Select Audio File", "", "wav,mp3,ogg,aiff");
        if (string.IsNullOrEmpty(path)) return;

        string targetFolder = "Assets/Resources/Music/";
        
        CreateFolderStructure();

        string fileName = Path.GetFileName(path);
        string destPath = targetFolder + fileName;
        
        if (File.Exists(destPath))
        {
            if (EditorUtility.DisplayDialog("File found", $"the file {fileName} already exists. replace?", "yes", "no"))
            {
                AssetDatabase.DeleteAsset(destPath);
                AssetDatabase.Refresh();
            }
            else
            {
                return;
            }
        }
        
        FileUtil.CopyFileOrDirectory(path, destPath);
        AssetDatabase.Refresh();

    }

    private void CheckMusicInResources()
    {
        AudioClip[] allAudioClips = Resources.FindObjectsOfTypeAll<AudioClip>();
        Debug.Log($"clips founded: {allAudioClips.Length}");
        
        foreach (AudioClip clip in allAudioClips)
        {
            string path = AssetDatabase.GetAssetPath(clip);
            Debug.Log($"    {clip.name} - {path}");
        }
        
        if (allAudioClips.Length == 0)
        {
            Debug.LogError("no msusic found");
        }
    }
}