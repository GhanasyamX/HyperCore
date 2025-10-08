# HyperCore Saver System

A generic, lightweight saving and loading system for Unity games. This system provides a PlayerPrefs-like API but with file-based persistence and support for complex objects.

## Features

- **Generic Interface**: One interface (`ISaver`) for all saving operations
- **Multiple Implementations**: JSON file-based and memory-based savers
- **Type Safety**: Support for strings, integers, floats, booleans, and custom serializable objects
- **Dependency Injection**: Integration with HyperCore DI system
- **Auto-Save**: Configurable automatic saving at intervals and on application events
- **Thread Safety**: Safe to use from multiple threads (with proper implementation)
- **Easy to Use**: Static `GameData` class provides PlayerPrefs-like convenience methods

## Quick Start

### Basic Usage with GameData (Recommended)

```csharp
using SHS.HyperCore.Core.Saver;

// Save basic types
GameData.SetString("PlayerName", "John Doe");
GameData.SetInt("HighScore", 12345);
GameData.SetFloat("Volume", 0.8f);
GameData.SetBool("TutorialCompleted", true);

// Load basic types
string playerName = GameData.GetString("PlayerName", "Default");
int highScore = GameData.GetInt("HighScore", 0);
float volume = GameData.GetFloat("Volume", 1.0f);
bool tutorialDone = GameData.GetBool("TutorialCompleted", false);

// Save custom objects
var playerData = new PlayerData("Alice", 5);
GameData.SetObject("PlayerData", playerData);

// Load custom objects
var loadedData = GameData.GetObject<PlayerData>("PlayerData");

// Save changes to disk
GameData.Save();
```

### Using SaverManager Component

1. Add the `SaverManager` component to a GameObject in your scene
2. Configure the settings in the inspector:
   - **Saver Type**: Choose between JsonFile or Memory
   - **File Name**: Name of the save file (for JsonFile saver)
   - **Set As Default**: Whether to set this as the default saver
   - **Register With DI**: Whether to register with dependency injection
   - **Auto Save Settings**: Configure automatic saving behavior

### Direct Saver Usage

```csharp
using SHS.HyperCore.Core.Saver;

// Create a specific saver
ISaver saver = SaverFactory.CreateJsonFileSaver("MyGameData");

// Use the saver directly
saver.SetString("Key", "Value");
string value = saver.GetString("Key", "Default");
saver.Save();
```

### Dependency Injection Usage

```csharp
using SHS.HyperCore.DI;
using SHS.HyperCore.Core.Saver;

public class GameManager : MonoBehaviour
{
    [Inject] private ISaver saver;

    private void Start()
    {
        // Use the injected saver
        int score = saver.GetInt("Score", 0);
        Debug.Log($"Current score: {score}");
    }
}
```

## API Reference

### ISaver Interface

The core interface that all savers implement:

```csharp
public interface ISaver
{
    // Basic types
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

Factory class for creating saver instances:

```csharp
// Create different types of savers
ISaver fileSaver = SaverFactory.CreateJsonFileSaver("MyData");
ISaver memorySaver = SaverFactory.CreateMemorySaver();

// Access the default saver
ISaver defaultSaver = SaverFactory.Default;

// Set up a custom default saver
SaverFactory.SetupDefault(SaverType.JsonFile, "CustomDefault");
```

### GameData

Static utility class for convenient access:

```csharp
// All ISaver methods are available as static methods
GameData.SetInt("Score", 100);
int score = GameData.GetInt("Score");
GameData.Save();
```

## Saver Types

### JsonFileSaver

- **Storage**: JSON files in `Application.persistentDataPath`
- **Persistence**: Data survives application restart
- **Performance**: Good for moderate amounts of data
- **Use Case**: Primary save system for most games

```csharp
var saver = new JsonFileSaver("MyGameSave");
```

### MemorySaver

- **Storage**: RAM only
- **Persistence**: Data lost when application closes
- **Performance**: Very fast
- **Use Case**: Temporary data, testing, or session-only data

```csharp
var saver = new MemorySaver();
```

## Custom Objects

To save custom objects, make them serializable:

```csharp
[System.Serializable]
public class PlayerData
{
    public string name;
    public int level;
    public float experience;
    public bool[] unlockedLevels;
    
    // Unity's JsonUtility requires parameterless constructor
    public PlayerData() { }
}

// Usage
var playerData = new PlayerData { name = "Player", level = 5 };
GameData.SetObject("Player", playerData);
var loaded = GameData.GetObject<PlayerData>("Player");
```

## Best Practices

1. **Use GameData for simple access**: For most use cases, the static `GameData` class is the easiest way to save and load data.

2. **Set up SaverManager early**: Add the `SaverManager` component to a persistent GameObject (like a GameManager) that loads early in your game.

3. **Save frequently**: Call `Save()` after important player actions, not just on application quit.

4. **Handle serialization errors**: Wrap object save/load operations in try-catch blocks for robust error handling.

5. **Use meaningful keys**: Use consistent, descriptive key names with a naming convention (e.g., "Player.Name", "Settings.Volume").

6. **Validate loaded data**: Always provide sensible default values and validate loaded data before using it.

## File Locations

JsonFileSaver stores files in:
- **Windows**: `%userprofile%/AppData/LocalLow/<companyname>/<productname>/`
- **macOS**: `~/Library/Application Support/<companyname>/<productname>/`
- **Linux**: `~/.config/unity3d/<companyname>/<productname>/`

## Error Handling

The system includes comprehensive error handling:

- Invalid keys (null/empty) throw `ArgumentException`
- Serialization errors are logged and re-thrown
- File I/O errors are logged with detailed messages
- Default values are returned when keys don't exist

## Thread Safety

- **JsonFileSaver**: Thread-safe for reading, but save operations should be called from the main thread
- **MemorySaver**: Thread-safe for all operations
- **GameData**: Inherits thread safety from the underlying saver

## Performance Considerations

- **JsonFileSaver**: Serializes entire dataset on each save - suitable for small to medium datasets
- **MemorySaver**: Very fast, but limited by available RAM
- **Auto-save**: Configure intervals appropriately to balance data safety and performance
- **Large objects**: Consider breaking large objects into smaller pieces for better performance

## Examples

See `ExampleData.cs` for complete examples of serializable data classes including:
- `PlayerData`: Player progression, stats, and unlocked content
- `GameSettings`: Audio, graphics, and gameplay preferences

## Migration from PlayerPrefs

The `GameData` class provides a drop-in replacement for most PlayerPrefs usage:

```csharp
// Before (PlayerPrefs)
PlayerPrefs.SetString("Name", "Player");
string name = PlayerPrefs.GetString("Name", "Default");
PlayerPrefs.Save();

// After (GameData)
GameData.SetString("Name", "Player");
string name = GameData.GetString("Name", "Default");
GameData.Save();
```

Additional benefits over PlayerPrefs:
- Support for complex objects
- File-based storage (easier to backup/transfer)
- Better cross-platform compatibility
- More flexible configuration options