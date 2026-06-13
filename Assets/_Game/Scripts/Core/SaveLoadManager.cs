using System.IO;
using UnityEngine;

namespace IfOnly.Core
{
    public class SaveLoadManager : MonoBehaviour
    {
        [SerializeField] private GlobalStateManager stateManager;
        [SerializeField] private string saveFileName = "save_slot_01.json";

        private bool lifecycleAutosaveEnabled;

        private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

        private void Awake()
        {
            if (stateManager == null)
            {
                stateManager = GlobalStateManager.Instance;
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && lifecycleAutosaveEnabled)
            {
                Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (lifecycleAutosaveEnabled)
            {
                Save();
            }
        }

        public void Save()
        {
            ResolveStateManager();
            if (stateManager == null)
            {
                Debug.LogWarning("Save skipped: GlobalStateManager missing.");
                return;
            }

            var json = JsonUtility.ToJson(stateManager.State.ToSaveData(), true);
            File.WriteAllText(SavePath, json);
        }

        public bool Load()
        {
            ResolveStateManager();
            if (stateManager == null || !File.Exists(SavePath))
            {
                return false;
            }

            var json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<SaveData>(json);
            stateManager.State.ApplySaveData(data);
            return true;
        }

        public bool HasSave()
        {
            return File.Exists(SavePath);
        }

        public void SetLifecycleAutosaveEnabled(bool enabled)
        {
            lifecycleAutosaveEnabled = enabled;
        }

        public void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }

        private void ResolveStateManager()
        {
            if (stateManager == null)
            {
                stateManager = GlobalStateManager.Instance;
            }
        }
    }
}
