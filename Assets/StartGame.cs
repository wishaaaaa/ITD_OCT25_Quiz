using UnityEngine;

public class StartGame : MonoBehaviour
{
    public GameObject sceneContent;
    private bool hasStarted;
    public void StartScene()
    {
        if (hasStarted || sceneContent == null) return;
        {
            sceneContent.SetActive(true);
            hasStarted = true;

            Debug.Log("Game Start");
        }
    }
}
