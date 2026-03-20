using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private string savePath;    // Store the path to where I am saving my file

    private void Awake()
    {
        savePath = Application.persistentDataPath + "/player_save.json";
    }
    
    // Save Game
    public void SaveGame(Vector3 playerPos)
    {
        PlayerSaveData data = new PlayerSaveData();
        data.position[0] = playerPos.x;
        data.position[1] = playerPos.y;
        data.position[2] = playerPos.z;

        string json = JsonUtility.ToJson(data, true);   //Optional 2nd argument. "true" makes the output human readable
        File.WriteAllText(savePath, json);
        Debug.Log("Game saved to: " + savePath);
    }

    // Load Game
    public Vector3 LoadGame()
    {
        if(File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);   // Load the JSON string from savePath

            PlayerSaveData data = JsonUtility.FromJson<PlayerSaveData>(json);   //Converts the JSON string into the PlayerSaveData
            Vector3 playerData = new Vector3(data.position[0], data.position[1], data.position[2]);
            return playerData;
        }

        Debug.LogWarning("No save file foung at " + savePath);
        return Vector3.zero;
    }
}
