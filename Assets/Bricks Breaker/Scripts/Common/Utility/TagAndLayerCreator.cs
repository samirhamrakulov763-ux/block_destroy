using UnityEngine;
using System.Collections.Generic;
using System.Reflection;

public class RuntimeTagAndLayerCreator : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        CreateTagsAndLayersAtRuntime();
    }
    
    static void CreateTagsAndLayersAtRuntime()
    {
        Debug.Log("Attempting to create tags and layers at runtime...");
        
        // Проверяем существование тегов
        bool blockTagExists = false;
        bool ballTagExists = false;
        
        try
        {
            // Простой способ проверить теги
            GameObject temp = new GameObject("TempTagChecker");
            
            // Пробуем установить теги
            temp.tag = "Block";
            blockTagExists = true;
            
            temp.tag = "Ball";
            ballTagExists = true;
            
            DestroyImmediate(temp);
            
            Debug.Log($"✅ Block tag exists: {blockTagExists}, Ball tag exists: {ballTagExists}");
        }
        catch (UnityException)
        {
            Debug.LogWarning("⚠️ Tags need to be created in Project Settings. Please run Tools → Create Tags and Layers in Editor.");
            
            // В runtime мы не можем создать теги, но можем предупредить
            #if UNITY_EDITOR
            Debug.Log("Opening TagManager for you...");
            UnityEditor.SettingsService.OpenProjectSettings("Project/Tags and Layers");
            #endif
        }
        
        // Настраиваем слои для физики (даже если теги не созданы)
        ConfigurePhysicsLayers();
    }
    
    static void ConfigurePhysicsLayers()
    {
        try
        {
            // Пытаемся получить индексы слоев по имени
            int blockLayer = LayerMask.NameToLayer("Block");
            int ballLayer = LayerMask.NameToLayer("Ball");
            
            // Если слои не найдены, используем пользовательские слои
            if (blockLayer == -1)
            {
                // Используем Layer 30 для Block
                blockLayer = 30;
                Debug.Log("Using Layer 30 for Block (temporary)");
            }
            
            if (ballLayer == -1)
            {
                // Используем Layer 29 для Ball
                ballLayer = 29;
                Debug.Log("Using Layer 29 for Ball (temporary)");
            }
            
            // Настраиваем игнорирование коллизий
            Physics2D.IgnoreLayerCollision(ballLayer, ballLayer, true);
            
            Debug.Log("✅ Runtime physics layers configured");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Error configuring physics: {e.Message}");
        }
    }
}