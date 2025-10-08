using UnityEngine;

namespace SHS.HyperCore.Core.Saver
{
    /// <summary>
    /// Static factory class for creating and managing saver instances.
    /// Provides easy access to different types of savers and a default global saver.
    /// </summary>
    public static class SaverFactory
    {
        private static ISaver _defaultSaver;

        /// <summary>
        /// Gets or sets the default global saver instance.
        /// If not set, creates a new JsonFileSaver with default settings.
        /// </summary>
        public static ISaver Default
        {
            get
            {
                if (_defaultSaver == null)
                {
                    _defaultSaver = CreateJsonFileSaver();
                }
                return _defaultSaver;
            }
            set => _defaultSaver = value;
        }

        /// <summary>
        /// Creates a new JSON file-based saver.
        /// </summary>
        /// <param name="fileName">The name of the save file (without extension). Default is "SaveData".</param>
        /// <returns>A new JsonFileSaver instance.</returns>
        public static ISaver CreateJsonFileSaver(string fileName = "SaveData")
        {
            return new JsonFileSaver(fileName);
        }

        /// <summary>
        /// Creates a new memory-based saver.
        /// Data will be lost when the application closes.
        /// </summary>
        /// <returns>A new MemorySaver instance.</returns>
        public static ISaver CreateMemorySaver()
        {
            return new MemorySaver();
        }

        /// <summary>
        /// Creates a saver based on the specified type.
        /// </summary>
        /// <param name="saverType">The type of saver to create.</param>
        /// <param name="fileName">The file name for file-based savers (ignored for memory savers).</param>
        /// <returns>A new saver instance of the specified type.</returns>
        public static ISaver CreateSaver(SaverType saverType, string fileName = "SaveData")
        {
            return saverType switch
            {
                SaverType.JsonFile => CreateJsonFileSaver(fileName),
                SaverType.Memory => CreateMemorySaver(),
                _ => throw new System.ArgumentException($"Unknown saver type: {saverType}")
            };
        }

        /// <summary>
        /// Resets the default saver to null, forcing it to be recreated on next access.
        /// </summary>
        public static void ResetDefault()
        {
            _defaultSaver = null;
        }

        /// <summary>
        /// Sets up the default saver with the specified configuration.
        /// </summary>
        /// <param name="saverType">The type of saver to use as default.</param>
        /// <param name="fileName">The file name for file-based savers.</param>
        public static void SetupDefault(SaverType saverType, string fileName = "SaveData")
        {
            _defaultSaver = CreateSaver(saverType, fileName);
        }
    }

    /// <summary>
    /// Enum defining the available types of savers.
    /// </summary>
    public enum SaverType
    {
        /// <summary>
        /// JSON file-based saver that persists data to disk.
        /// </summary>
        JsonFile,

        /// <summary>
        /// Memory-based saver that stores data in RAM (lost on application close).
        /// </summary>
        Memory
    }
}