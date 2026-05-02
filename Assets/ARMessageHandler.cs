using UnityEngine;

public class ARMessageHandler : MonoBehaviour
{
    private const int CubeIndex = 0;
    private const int CouchIndex = 1;

    public void LoadObject(string objectName)
    {
        Debug.Log("Flutter sent: " + objectName);

        var menuManager = FindObjectOfType<ARTemplateMenuManager>();
        if (menuManager == null)
        {
            Debug.LogError("ARTemplateMenuManager not found!");
            SendMessageToFlutter("ERROR: MenuManager not found");
            return;
        }

        switch (objectName)
        {
            case "Cube":
                menuManager.SetObjectToSpawn(CubeIndex);
                SendMessageToFlutter("Loaded: Cube");
                break;
            case "Medium Couch":
                menuManager.SetObjectToSpawn(CouchIndex);
                SendMessageToFlutter("Loaded: Medium Couch");
                break;
            default:
                Debug.LogWarning($"Unknown object: {objectName}");
                SendMessageToFlutter("ERROR: Unknown object: " + objectName);
                break;
        }
    }

    // flutter_embed_unity receives messages via this exact method signature
    void SendMessageToFlutter(string message)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        activity.Call("sendMessageToFlutter", message);
#else
        Debug.Log("SendMessageToFlutter (editor): " + message);
#endif
    }
}