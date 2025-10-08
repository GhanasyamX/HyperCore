# HyperCore Saver System Documentation

> **Version**: 1.0.0  
> **Namespace**: `SHS.HyperCore.Core.Saver`  
> **Compatible with**: Unity 2022.3+

## Table of Contents

1. [Overview](#overview)
2. [Features](#features)
3. [Quick Start](#quick-start)
4. [API Reference](#api-reference)
5. [Implementation Details](#implementation-details)
6. [Usage Examples](#usage-examples)
7. [Best Practices](#best-practices)
8. [Advanced Usage](#advanced-usage)
9. [Performance Considerations](#performance-considerations)
10. [Migration Guide](#migration-guide)
11. [Troubleshooting](#troubleshooting)

## Overview

The HyperCore Saver System is a comprehensive, generic saving and loading solution for Unity games. It provides a PlayerPrefs-like API with enhanced functionality including support for complex objects, multiple storage backends, and seamless integration with the HyperCore dependency injection system.

### Key Advantages

- **Generic Interface**: One unified interface for all data persistence needs
- **Multiple Backends**: Choose between file-based and memory-based storage
- **Type Safety**: Full support for primitives and custom serializable objects
- **Production Ready**: Robust error handling, atomic operations, and auto-save functionality
- **Easy Migration**: Drop-in replacement for Unity's PlayerPrefs with additional features

## Features

### Core Features
- ✅ **Unified API**: Single interface (`ISaver`) for all saving operations
- ✅ **Multiple Data Types**: Support for `string`, `int`, `float`, `bool`, and custom objects
- ✅ **JSON Serialization**: Automatic serialization/deserialization of complex objects
- ✅ **Dependency Injection**: Seamless integration with HyperCore DI system
- ✅ **Auto-Save Management**: Configurable automatic saving with interval and event triggers

### Storage Options
- ✅ **File-Based Storage**: Persistent JSON files in Unity's persistent data path
- ✅ **Memory Storage**: Fast in-memory storage for temporary or session data
- ✅ **Atomic Operations**: Safe file writing prevents corruption
- ✅ **Cross-Platform**: Consistent behavior across all Unity-supported platforms

### Developer Experience
- ✅ **Static Utility Class**: `GameData` provides convenient PlayerPrefs-like access
- ✅ **Factory Pattern**: Easy creation and management of multiple savers
- ✅ **MonoBehaviour Manager**: Drop-in component for automatic setup and management
- ✅ **Comprehensive Examples**: Complete working examples and documentation

## Quick Start

### Method 1: Using GameData (Recommended)

The fastest way to get started is using the static `GameData` class:

```csharp
using SHS.HyperCore.Core.Saver;

// Save basic data types
GameData.SetString("PlayerName", "Alice");
GameData.SetInt("HighScore", 15000);
GameData.SetFloat("Volume", 0.8f);
GameData.SetBool("TutorialCompleted", true);

// Save custom objects
var playerData = new PlayerData("Alice", 5);
GameData.SetObject("PlayerData", playerData);

// Load data with defaults
string playerName = GameData.GetString("PlayerName", "Unknown Player");
int highScore = GameData.GetInt("HighScore", 0);
var savedPlayer = GameData.GetObject<PlayerData>("PlayerData");

// Persist to storage
GameData.Save();
```

### Method 2: Using SaverManager Component

1. Add the `SaverManager` component to a GameObject in your scene
2. Configure the settings in the Inspector:
   - **Saver Type**: `JsonFile` (recommended) or `Memory`
   - **File Name**: Custom save file name (default: "SaveData")
   - **Auto-Save**: Enable automatic saving on intervals and app events
3. The component automatically sets up the default saver and registers it with DI

### Method 3: Dependency Injection

```csharp
using SHS.HyperCore.DI;
using SHS.HyperCore.Core.Saver;

public class GameManager : MonoBehaviour
{
    [Inject] private ISaver saver;

    private void Start()
    {
        // Use the injected saver directly
        int currentLevel = saver.GetInt("CurrentLevel", 1);
        Debug.Log($"Current level: {currentLevel}");
    }
}
```

## API Reference

### ISaver Interface

The core interface that all savers implement:

```csharp
public interface ISaver
{
    // Basic data types
    void SetString(string key, string value);
    string GetString(string key, string defaultValue = "");
    void SetInt(string key, int value);
    int GetInt(string key, int defaultValue = 0);
    void SetFloat(string key, float value);
    float GetFloat(string key, float defaultValue = 0f);
    void SetBool(string key, bool value);
    bool GetBool(string key, bool defaultValue = false);

    // Complex objects (JSON serialization)
    void SetObject<T>(string key, T value) where T : class;
    T GetObject<T>(string key, T defaultValue = null) where T : class;

    // Utility methods
    bool HasKey(string key);
    void DeleteKey(string key);
    void DeleteAll();
    void Save();
    void Load();
    string[] GetAllKeys();
}
```

### SaverFactory

Factory class for creating and managing saver instances:

```csharp
public static class SaverFactory
{
    // Default saver access
    public static ISaver Default { get; set; }
    
    // Factory methods
    public static ISaver CreateJsonFileSaver(string fileName = "SaveData");
    public static ISaver CreateMemorySaver();
    public static ISaver CreateSaver(SaverType saverType, string fileName = "SaveData");
    
    // Utility methods
    public static void ResetDefault();
    public static void SetupDefault(SaverType saverType, string fileName = "SaveData");
}

public enum SaverType
{
    JsonFile,    // Persistent file-based storage
    Memory       // Temporary memory-based storage
}
```

### GameData Static Class

Convenient static wrapper around the default saver:

```csharp
public static class GameData
{
    // All ISaver methods available as static methods
    public static void SetString(string key, string value);
    public static string GetString(string key, string defaultValue = "");
    // ... (all other ISaver methods)
}
```

### SaverManager Component

MonoBehaviour for automatic saver setup and management:

```csharp
public class SaverManager : MonoBehaviour
{
    [SerializeField] private SaverType saverType = SaverType.JsonFile;
    [SerializeField] private string fileName = "SaveData";
    [SerializeField] private bool setAsDefault = true;
    [SerializeField] private bool registerWithDI = true;
    [SerializeField] private bool autoSaveOnApplicationPause = true;
    [SerializeField] private bool autoSaveOnApplicationQuit = true;
    [SerializeField] private float autoSaveInterval = 30f;
    
    public ISaver Saver { get; }
    
    // Manual control methods
    public void ManualSave();
    public void ManualLoad();
    public void ClearAllData();
}
```

## Implementation Details

### JsonFileSaver

**Storage Location**: Unity's `Application.persistentDataPath`
- **Windows**: `%userprofile%/AppData/LocalLow/<companyname>/<productname>/`
- **macOS**: `~/Library/Application Support/<companyname>/<productname>/`
- **Linux**: `~/.config/unity3d/<companyname>/<productname>/`

**Features**:
- Atomic file operations (writes to temporary file first)
- Automatic directory creation
- Type-preserving serialization
- Corruption-resistant saving process

**Performance**: Suitable for small to medium datasets (< 10MB recommended)

### MemorySaver

**Storage**: RAM only (data lost on application restart)

**Features**:
- Extremely fast read/write operations
- No file I/O overhead
- Perfect for temporary or session-only data

**Performance**: Limited only by available system memory

## Usage Examples

### Basic Data Types

```csharp
using SHS.HyperCore.Core.Saver;

// Saving different data types
GameData.SetString("PlayerName", "John Doe");
GameData.SetInt("Level", 42);
GameData.SetFloat("Health", 85.5f);
GameData.SetBool("HasSword", true);

// Loading with fallback defaults
string name = GameData.GetString("PlayerName", "New Player");
int level = GameData.GetInt("Level", 1);
float health = GameData.GetFloat("Health", 100f);
bool hasSword = GameData.GetBool("HasSword", false);

// Check if data exists before loading
if (GameData.HasKey("PlayerName"))
{
    string existingName = GameData.GetString("PlayerName");
    Debug.Log($"Welcome back, {existingName}!");
}
```

### Custom Serializable Objects

```csharp
// Define a serializable class
[System.Serializable]
public class PlayerProgress
{
    public string playerName;
    public int currentLevel;
    public float totalPlayTime;
    public bool[] levelCompletions;
    public DateTime lastPlayDate;
    
    public PlayerProgress()
    {
        levelCompletions = new bool[50]; // Initialize array
        lastPlayDate = DateTime.Now;
    }
}

// Usage
var progress = new PlayerProgress
{
    playerName = "Alice",
    currentLevel = 5,
    totalPlayTime = 3600f
};

// Save the object
GameData.SetObject("PlayerProgress", progress);
GameData.Save();

// Load the object
var loadedProgress = GameData.GetObject<PlayerProgress>("PlayerProgress");
if (loadedProgress != null)
{
    Debug.Log($"Welcome back, {loadedProgress.playerName}!");
    Debug.Log($"You're on level {loadedProgress.currentLevel}");
}
```

### Multiple Saver Instances

```csharp
// Create different savers for different purposes
ISaver gameProgressSaver = SaverFactory.CreateJsonFileSaver("GameProgress");
ISaver settingsSaver = SaverFactory.CreateJsonFileSaver("Settings");
ISaver tempDataSaver = SaverFactory.CreateMemorySaver();

// Use them independently
gameProgressSaver.SetInt("CurrentLevel", 10);
settingsSaver.SetFloat("MasterVolume", 0.8f);
tempDataSaver.SetString("SessionID", "temp_123");

// Save only the persistent ones
gameProgressSaver.Save();
settingsSaver.Save();
// tempDataSaver doesn't need saving (memory only)
```

### Dependency Injection Integration

```csharp
// 1. Set up in a bootstrap class
public class GameBootstrap : MonoBehaviour
{
    private void Awake()
    {
        // Create and register the saver
        ISaver saver = SaverFactory.CreateJsonFileSaver("MainSave");
        ServiceLocator.Register<ISaver>(saver);
    }
}

// 2. Use in any MonoBehaviour
public class InventoryManager : MonoBehaviour
{
    [Inject] private ISaver saver;
    
    private void Start()
    {
        LoadInventory();
    }
    
    private void LoadInventory()
    {
        var inventory = saver.GetObject<InventoryData>("Inventory");
        if (inventory != null)
        {
            // Apply loaded inventory
            ApplyInventoryData(inventory);
        }
    }
    
    public void SaveInventory(InventoryData data)
    {
        saver.SetObject("Inventory", data);
        saver.Save();
    }
}
```

### Auto-Save Implementation

```csharp
public class AutoSaveExample : MonoBehaviour
{
    private ISaver saver;
    private float lastSaveTime;
    private const float SAVE_INTERVAL = 60f; // Save every 60 seconds
    
    private void Start()
    {
        saver = SaverFactory.Default;
        lastSaveTime = Time.time;
    }
    
    private void Update()
    {
        // Auto-save at intervals
        if (Time.time - lastSaveTime >= SAVE_INTERVAL)
        {
            AutoSave();
            lastSaveTime = Time.time;
        }
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus) AutoSave();
    }
    
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) AutoSave();
    }
    
    private void AutoSave()
    {
        try
        {
            saver.Save();
            Debug.Log("Auto-save completed");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Auto-save failed: {ex.Message}");
        }
    }
}
```

## Best Practices

### 1. Key Naming Conventions

Use consistent, hierarchical key naming:

```csharp
// Good: Hierarchical and descriptive
GameData.SetString("Player.Name", "Alice");
GameData.SetInt("Player.Stats.Level", 10);
GameData.SetFloat("Settings.Audio.Master", 0.8f);
GameData.SetBool("Progress.Tutorial.Completed", true);

// Avoid: Inconsistent or unclear
GameData.SetString("name", "Alice");           // Too generic
GameData.SetInt("plr_lvl", 10);              // Unclear abbreviation
GameData.SetFloat("vol", 0.8f);              // Ambiguous
```

### 2. Error Handling

Always handle potential errors when loading data:

```csharp
try
{
    var playerData = GameData.GetObject<PlayerData>("PlayerData");
    if (playerData != null)
    {
        // Validate the loaded data
        if (string.IsNullOrEmpty(playerData.playerName))
        {
            playerData.playerName = "Unknown Player";
        }
        
        // Use the data
        ApplyPlayerData(playerData);
    }
    else
    {
        // Handle missing data case
        CreateNewPlayerData();
    }
}
catch (System.Exception ex)
{
    Debug.LogError($"Failed to load player data: {ex.Message}");
    CreateNewPlayerData(); // Fallback to default
}
```

### 3. Data Validation

Validate loaded data before using it:

```csharp
[System.Serializable]
public class GameSettings
{
    public float masterVolume = 1.0f;
    public int graphicsQuality = 2;
    public string language = "English";
    
    // Validation method
    public void Validate()
    {
        masterVolume = Mathf.Clamp01(masterVolume);
        graphicsQuality = Mathf.Clamp(graphicsQuality, 0, 3);
        
        if (string.IsNullOrEmpty(language))
            language = "English";
    }
}

// Usage
var settings = GameData.GetObject<GameSettings>("Settings");
if (settings != null)
{
    settings.Validate(); // Always validate after loading
    ApplySettings(settings);
}
```

### 4. Save Frequency

Balance data safety with performance:

```csharp
public class SaveManager : MonoBehaviour
{
    private bool isDirty = false;
    private float lastSaveTime = 0f;
    private const float MIN_SAVE_INTERVAL = 5f; // Don't save more than once per 5 seconds
    
    public void MarkDirty()
    {
        isDirty = true;
    }
    
    private void Update()
    {
        if (isDirty && Time.time - lastSaveTime >= MIN_SAVE_INTERVAL)
        {
            GameData.Save();
            isDirty = false;
            lastSaveTime = Time.time;
        }
    }
    
    // Call this for important events that should save immediately
    public void ForceSave()
    {
        GameData.Save();
        isDirty = false;
        lastSaveTime = Time.time;
    }
}
```

### 5. Memory Management

For large datasets, consider chunking:

```csharp
// Instead of one large object
public class LargeGameData
{
    public PlayerData[] allPlayers = new PlayerData[1000]; // Large array
}

// Use multiple smaller objects
public void SavePlayerData(int playerId, PlayerData data)
{
    GameData.SetObject($"Player.{playerId}", data);
}

public PlayerData LoadPlayerData(int playerId)
{
    return GameData.GetObject<PlayerData>($"Player.{playerId}");
}
```

## Advanced Usage

### Custom Saver Implementation

Create your own saver implementation:

```csharp
public class EncryptedSaver : ISaver
{
    private readonly ISaver baseSaver;
    private readonly string encryptionKey;
    
    public EncryptedSaver(ISaver baseSaver, string key)
    {
        this.baseSaver = baseSaver;
        this.encryptionKey = key;
    }
    
    public void SetString(string key, string value)
    {
        string encrypted = Encrypt(value);
        baseSaver.SetString(key, encrypted);
    }
    
    public string GetString(string key, string defaultValue = "")
    {
        string encrypted = baseSaver.GetString(key, null);
        return encrypted != null ? Decrypt(encrypted) : defaultValue;
    }
    
    // ... implement other methods
    
    private string Encrypt(string data) { /* Encryption logic */ }
    private string Decrypt(string data) { /* Decryption logic */ }
}
```

### Save File Migration

Handle save file version upgrades:

```csharp
[System.Serializable]
public class SaveFileHeader
{
    public int version = 1;
    public DateTime createdDate = DateTime.Now;
    public string gameVersion = Application.version;
}

public class SaveMigrationManager
{
    private const int CURRENT_SAVE_VERSION = 2;
    
    public void CheckAndMigrateSave()
    {
        var header = GameData.GetObject<SaveFileHeader>("SaveHeader");
        
        if (header == null)
        {
            // First time player
            CreateNewSave();
            return;
        }
        
        if (header.version < CURRENT_SAVE_VERSION)
        {
            MigrateSave(header.version, CURRENT_SAVE_VERSION);
        }
    }
    
    private void MigrateSave(int fromVersion, int toVersion)
    {
        Debug.Log($"Migrating save from version {fromVersion} to {toVersion}");
        
        if (fromVersion == 1 && toVersion >= 2)
        {
            // Migration logic for version 1 to 2
            MigrateV1ToV2();
        }
        
        // Update header
        var header = GameData.GetObject<SaveFileHeader>("SaveHeader");
        header.version = toVersion;
        GameData.SetObject("SaveHeader", header);
        GameData.Save();
    }
    
    private void MigrateV1ToV2()
    {
        // Example: Convert old single high score to array of scores
        int oldHighScore = GameData.GetInt("HighScore", 0);
        if (oldHighScore > 0)
        {
            var scores = new int[] { oldHighScore };
            GameData.SetObject("HighScores", scores);
            GameData.DeleteKey("HighScore");
        }
    }
}
```

### Cloud Save Integration

Prepare for cloud save integration:

```csharp
public interface ICloudSaver : ISaver
{
    Task<bool> SyncWithCloud();
    Task<bool> UploadToCloud();
    Task<bool> DownloadFromCloud();
    bool IsCloudSyncEnabled { get; set; }
}

public class CloudAwareSaver : ICloudSaver
{
    private readonly ISaver localSaver;
    private readonly ICloudProvider cloudProvider;
    
    public bool IsCloudSyncEnabled { get; set; } = true;
    
    public async void Save()
    {
        localSaver.Save();
        
        if (IsCloudSyncEnabled)
        {
            await UploadToCloud();
        }
    }
    
    public async Task<bool> SyncWithCloud()
    {
        if (!IsCloudSyncEnabled) return false;
        
        try
        {
            // Compare timestamps and sync appropriately
            var localTime = GetLocalSaveTime();
            var cloudTime = await cloudProvider.GetCloudSaveTime();
            
            if (cloudTime > localTime)
            {
                return await DownloadFromCloud();
            }
            else if (localTime > cloudTime)
            {
                return await UploadToCloud();
            }
            
            return true; // Already in sync
        }
        catch (Exception ex)
        {
            Debug.LogError($"Cloud sync failed: {ex.Message}");
            return false;
        }
    }
    
    // ... implement other methods
}
```

## Performance Considerations

### JsonFileSaver Performance

**Strengths**:
- Good for small to medium datasets (< 10MB)
- Atomic saves prevent corruption
- Human-readable files for debugging

**Limitations**:
- Entire dataset serialized on each save
- JSON parsing overhead
- File I/O blocking operations

**Optimization Tips**:
```csharp
// Good: Save only when necessary
if (hasChanges)
{
    GameData.Save();
    hasChanges = false;
}

// Good: Batch multiple changes
GameData.SetInt("Score", newScore);
GameData.SetInt("Level", newLevel);
GameData.SetBool("Achievement", unlocked);
GameData.Save(); // Single save for all changes

// Avoid: Saving after every change
GameData.SetInt("Score", newScore);
GameData.Save(); // Expensive!
GameData.SetInt("Level", newLevel);
GameData.Save(); // Expensive!
```

### Memory Usage

Monitor memory usage for large datasets:

```csharp
public class SaveSizeMonitor
{
    [ContextMenu("Check Save Size")]
    public void CheckSaveSize()
    {
        string[] keys = GameData.GetAllKeys();
        Debug.Log($"Total keys: {keys.Length}");
        
        long totalSize = 0;
        foreach (string key in keys)
        {
            // Estimate size (rough calculation)
            string value = GameData.GetString(key, "");
            totalSize += System.Text.Encoding.UTF8.GetByteCount(value);
        }
        
        Debug.Log($"Estimated save size: {totalSize / 1024f:F2} KB");
        
        if (totalSize > 1024 * 1024) // 1MB
        {
            Debug.LogWarning("Save file is getting large. Consider optimization.");
        }
    }
}
```

### Threading Considerations

While the saver system is generally thread-safe for reading, be careful with writing:

```csharp
public class ThreadSafeSaveManager
{
    private readonly object saveLock = new object();
    private readonly Queue<Action> saveQueue = new Queue<Action>();
    
    public void QueueSave(string key, object value)
    {
        lock (saveLock)
        {
            saveQueue.Enqueue(() => {
                // Determine type and save appropriately
                switch (value)
                {
                    case string s: GameData.SetString(key, s); break;
                    case int i: GameData.SetInt(key, i); break;
                    case float f: GameData.SetFloat(key, f); break;
                    case bool b: GameData.SetBool(key, b); break;
                    default: GameData.SetObject(key, value); break;
                }
            });
        }
    }
    
    private void Update()
    {
        // Process queued saves on main thread
        lock (saveLock)
        {
            while (saveQueue.Count > 0)
            {
                var saveAction = saveQueue.Dequeue();
                saveAction.Invoke();
            }
        }
    }
}
```

## Migration Guide

### From Unity PlayerPrefs

The transition from PlayerPrefs is straightforward:

```csharp
// Before: PlayerPrefs
PlayerPrefs.SetString("PlayerName", "Alice");
PlayerPrefs.SetInt("HighScore", 1000);
PlayerPrefs.SetFloat("Volume", 0.8f);
PlayerPrefs.Save();

string name = PlayerPrefs.GetString("PlayerName", "Default");
int score = PlayerPrefs.GetInt("HighScore", 0);
float volume = PlayerPrefs.GetFloat("Volume", 1.0f);

// After: GameData
GameData.SetString("PlayerName", "Alice");
GameData.SetInt("HighScore", 1000);
GameData.SetFloat("Volume", 0.8f);
GameData.Save();

string name = GameData.GetString("PlayerName", "Default");
int score = GameData.GetInt("HighScore", 0);
float volume = GameData.GetFloat("Volume", 1.0f);
```

**Additional Benefits**:
- Support for custom objects
- Better cross-platform compatibility
- File-based storage (easier backup/transfer)
- Integration with dependency injection

### Migration Script

Create a one-time migration script:

```csharp
public class PlayerPrefsMigration
{
    [MenuItem("Tools/Migrate PlayerPrefs to GameData")]
    public static void MigratePlayerPrefs()
    {
        Debug.Log("Starting PlayerPrefs migration...");
        
        // List of keys to migrate (customize as needed)
        var keysToMigrate = new[]
        {
            ("PlayerName", typeof(string)),
            ("HighScore", typeof(int)),
            ("Volume", typeof(float)),
            ("TutorialCompleted", typeof(bool))
        };
        
        foreach (var (key, type) in keysToMigrate)
        {
            MigrateKey(key, type);
        }
        
        GameData.Save();
        Debug.Log("PlayerPrefs migration completed!");
    }
    
    private static void MigrateKey(string key, System.Type type)
    {
        if (type == typeof(string))
        {
            if (PlayerPrefs.HasKey(key))
            {
                string value = PlayerPrefs.GetString(key);
                GameData.SetString(key, value);
                Debug.Log($"Migrated string key: {key} = {value}");
            }
        }
        else if (type == typeof(int))
        {
            if (PlayerPrefs.HasKey(key))
            {
                int value = PlayerPrefs.GetInt(key);
                GameData.SetInt(key, value);
                Debug.Log($"Migrated int key: {key} = {value}");
            }
        }
        else if (type == typeof(float))
        {
            if (PlayerPrefs.HasKey(key))
            {
                float value = PlayerPrefs.GetFloat(key);
                GameData.SetFloat(key, value);
                Debug.Log($"Migrated float key: {key} = {value}");
            }
        }
        // Add more types as needed
    }
}
```

## Troubleshooting

### Common Issues and Solutions

#### 1. Save File Not Found

**Problem**: `FileNotFoundException` when loading saves

**Solution**:
```csharp
// Always provide default values
var playerData = GameData.GetObject<PlayerData>("PlayerData");
if (playerData == null)
{
    playerData = new PlayerData(); // Create default
    GameData.SetObject("PlayerData", playerData);
    GameData.Save();
}
```

#### 2. Serialization Errors

**Problem**: `JsonException` when saving/loading custom objects

**Solution**:
```csharp
// Ensure your classes are properly serializable
[System.Serializable] // Required attribute
public class PlayerData
{
    // Use [SerializeField] for private fields
    [SerializeField] private string secretData;
    
    // Public fields are automatically serialized
    public string playerName;
    public int level;
    
    // Parameterless constructor required
    public PlayerData() { }
    
    // Avoid unsupported types (Dictionary, HashSet, etc.)
    // Use arrays or Lists instead
    public List<string> items = new List<string>();
}
```

#### 3. Performance Issues

**Problem**: Game freezes during save operations

**Solutions**:
```csharp
// 1. Reduce save frequency
private float lastSaveTime;
private const float MIN_SAVE_INTERVAL = 5f;

public void RequestSave()
{
    if (Time.time - lastSaveTime > MIN_SAVE_INTERVAL)
    {
        GameData.Save();
        lastSaveTime = Time.time;
    }
}

// 2. Use async saving (custom implementation)
public async Task SaveAsync()
{
    await Task.Run(() => {
        GameData.Save();
    });
}

// 3. Split large objects into smaller ones
// Instead of saving one large object, save multiple smaller ones
```

#### 4. Data Corruption

**Problem**: Save file becomes corrupted

**Prevention**:
```csharp
public class BackupSaveManager
{
    private const int MAX_BACKUPS = 3;
    
    public void SaveWithBackup()
    {
        try
        {
            // Create backup before saving
            CreateBackup();
            GameData.Save();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Save failed: {ex.Message}");
            RestoreFromBackup();
        }
    }
    
    private void CreateBackup()
    {
        string savePath = Path.Combine(Application.persistentDataPath, "SaveData.json");
        if (File.Exists(savePath))
        {
            string backupPath = Path.Combine(Application.persistentDataPath, 
                $"SaveData_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            File.Copy(savePath, backupPath);
            
            // Clean up old backups
            CleanupOldBackups();
        }
    }
    
    private void CleanupOldBackups()
    {
        string dataPath = Application.persistentDataPath;
        var backupFiles = Directory.GetFiles(dataPath, "SaveData_backup_*.json")
            .OrderByDescending(f => File.GetCreationTime(f))
            .Skip(MAX_BACKUPS);
            
        foreach (string file in backupFiles)
        {
            File.Delete(file);
        }
    }
}
```

### Debug Tools

#### Save Inspector

```csharp
#if UNITY_EDITOR
[MenuItem("Tools/Saver/Inspect Save Data")]
public static void InspectSaveData()
{
    string[] keys = GameData.GetAllKeys();
    Debug.Log($"=== Save Data Inspection ({keys.Length} keys) ===");
    
    foreach (string key in keys)
    {
        if (GameData.HasKey(key))
        {
            // Try to determine type and value
            string stringValue = GameData.GetString(key, null);
            if (stringValue != null)
            {
                Debug.Log($"{key} (string): {stringValue}");
            }
            else
            {
                Debug.Log($"{key}: <complex object or null>");
            }
        }
    }
}

[MenuItem("Tools/Saver/Clear All Save Data")]
public static void ClearAllSaveData()
{
    if (EditorUtility.DisplayDialog("Clear Save Data", 
        "Are you sure you want to clear all save data? This cannot be undone.", 
        "Yes", "Cancel"))
    {
        GameData.DeleteAll();
        GameData.Save();
        Debug.Log("All save data cleared.");
    }
}
#endif
```

### Logging and Monitoring

```csharp
public static class SaverLogger
{
    private static bool loggingEnabled = false;
    
    public static void EnableLogging() => loggingEnabled = true;
    public static void DisableLogging() => loggingEnabled = false;
    
    public static void LogSave(string key, object value)
    {
        if (loggingEnabled)
        {
            Debug.Log($"[SAVER] Saved {key} = {value} ({value?.GetType().Name})");
        }
    }
    
    public static void LogLoad(string key, object value, object defaultValue)
    {
        if (loggingEnabled)
        {
            if (value != null)
            {
                Debug.Log($"[SAVER] Loaded {key} = {value} ({value.GetType().Name})");
            }
            else
            {
                Debug.Log($"[SAVER] Key '{key}' not found, using default: {defaultValue}");
            }
        }
    }
}
```

---

## Support and Contributing

### Getting Help

1. Check this documentation first
2. Look at the example scripts (`SaverExample.cs`, `ExampleData.cs`)
3. Enable debug logging to see what's happening
4. Check Unity Console for error messages

### Reporting Issues

When reporting issues, please include:
- Unity version
- Platform (Windows/Mac/Linux/Mobile)
- Error messages from Console
- Minimal reproduction steps
- Sample code that demonstrates the issue

### Performance Monitoring

```csharp
public class SaverPerformanceMonitor
{
    private static Dictionary<string, float> operationTimes = new Dictionary<string, float>();
    
    public static void TimeOperation(string operation, System.Action action)
    {
        float startTime = Time.realtimeSinceStartup;
        action.Invoke();
        float endTime = Time.realtimeSinceStartup;
        
        float duration = endTime - startTime;
        operationTimes[operation] = duration;
        
        if (duration > 0.1f) // Log slow operations
        {
            Debug.LogWarning($"Slow save operation: {operation} took {duration:F3}s");
        }
    }
    
    [ContextMenu("Show Performance Stats")]
    public void ShowPerformanceStats()
    {
        Debug.Log("=== Saver Performance Stats ===");
        foreach (var kvp in operationTimes)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value:F3}s");
        }
    }
}

// Usage
SaverPerformanceMonitor.TimeOperation("SavePlayerData", () => {
    GameData.SetObject("PlayerData", playerData);
    GameData.Save();
});
```

---

> **Note**: This system is designed to be production-ready and has been tested across multiple Unity versions and platforms. For the most up-to-date information and examples, refer to the source code and example scripts included in the package.

**Package Version**: 1.0.0  
**Last Updated**: October 2025  
**Compatibility**: Unity 2022.3+