using FishNet.Object;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


public class IsOwner : NetworkBehaviour
{
    public Camera playerCamera;
    public AudioListener audioListener;
    public PlayerInput playerInput;
    public SkinnedMeshRenderer playerMesh;

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        
        if (Owner.IsLocalClient)
        {
            gameObject.tag = "Player";
            playerCamera.enabled = true;
            playerInput.enabled = true;
            audioListener.enabled = true;
        }
        else
        {
            gameObject.tag = "MultiPlayer";
            playerCamera.enabled = false;
            StartCoroutine(enableMesh());
            audioListener.enabled = false;
        }
    }

    private IEnumerator enableMesh()
    {
        do
        {
            if (playerMesh.enabled)
                break;

            yield return new WaitForSeconds(2f);
            playerMesh.enabled = true;

        } while (true);
    }
}
