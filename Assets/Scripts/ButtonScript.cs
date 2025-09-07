using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
{
    public int prefabsToLoad;

    public void LoadGame()
    {
        DataHolder.prefabsToLoad = prefabsToLoad;
        SceneManager.LoadScene("Assets/Scenes/SampleScene.unity");
    }
}