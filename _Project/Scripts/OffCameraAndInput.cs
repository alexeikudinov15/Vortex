using UnityEngine;
using Mirror;

public class OffCameraAndInput : NetworkBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GameObject cameraPivot;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (!isLocalPlayer)
        {
            playerController.canControl = false;
            return;
        } 
        else
        {
            playerController.canControl = true;
        }

        if (GameManager.Instance.activePlayer != this)
            GameManager.Instance.activePlayer = gameObject;

        GameManager.Instance.activeCamera.transform.SetParent(cameraPivot.transform);
        GameManager.Instance.activeCamera.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }
}
