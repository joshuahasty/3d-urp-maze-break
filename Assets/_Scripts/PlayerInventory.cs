using FishNet.Object;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    // [SerializeField] private Inventory m_inventory;
    // public Inventory Inventory
    // {
    //     get => m_inventory;
    //     set => m_inventory = value;
    // }

    // public Transform MyTransform => transform;

    // public override void OnStartNetwork()
    // {
    //     base.OnStartNetwork();
        
    //     if (Owner.IsLocalClient)
    //     {
    //         Inventory.CmdRefreshAllFromServer();
    //         VaultInventory.OnPlayerSpawn.Invoke(this);
    //     }
    // }

    // public override void OnStartClient()
    // {
    //     base.OnStartClient();

    //     // refreshes on reload
    //     Inventory.Initialize(this, true);
    // }
}
