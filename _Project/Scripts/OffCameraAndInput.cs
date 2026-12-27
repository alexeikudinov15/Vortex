using UnityEngine;
using Mirror;

public class OffCameraAndInput : NetworkBehaviour
{
    [SerializeField] private GameObject camera;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerCamera playerCamera;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!isLocalPlayer)
        {
            camera.SetActive(false);
            // playerCamera.enabled = false;
            playerController.enabled = false;
        }
    }
}
