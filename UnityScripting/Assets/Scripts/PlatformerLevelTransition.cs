using UnityEngine;

public static class PlatformerLevelTransition
{
    private static readonly Vector3 secondLevelSpawn = new Vector3(90.0f, 1.0f, 0.0f);

    public static void TeleportToSecondLevel(Transform player)
    {
        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.TeleportTo(secondLevelSpawn);
        }

        CameraFollow cameraFollow = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(player);
        }
    }
}
