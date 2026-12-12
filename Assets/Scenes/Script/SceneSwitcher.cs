using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void OpenScene(int Index)
    {
        SceneManager.LoadScene(Index);
    }
}
