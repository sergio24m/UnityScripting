using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelFinish : MonoBehaviour
{
    [SerializeField] private string targetSceneName;

    private bool activated;

    public void SetTargetSceneName(string sceneName)
    {
        targetSceneName = sceneName;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated || !other.TryGetComponent(out PlayerController _))
        {
            return;
        }

        activated = true;

        if (targetSceneName == "Level2")
        {
            PlatformerLevelTransition.TeleportToSecondLevel(other.transform);
        }
        else if (!string.IsNullOrEmpty(targetSceneName))
        {
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
