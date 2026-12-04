using UnityEngine;
using UnityEngine.SceneManagement;

public class clickScnceHQ : MonoBehaviour
{
    public static clickScnceHQ Instance;
    private void Awake() {
        Instance = this;
    }
    public void LoadMyScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}