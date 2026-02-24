using FishNet.Object;

public class StartPortal : NetworkBehaviour
{

    public override void OnStartNetwork()
    {
        base.OnStartNetwork();
        if (IsClientStarted)
        {
            PortalService.get().StartPortal();
        } 
    }
}
