
using DamianGonzalez.Portals;
using System.Collections.Generic;
using UnityEngine;

public class PortalService : MonoBehaviour
{

    public List<PortalSetup> portalSetup;

    public static PortalService instance = null;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public static PortalService get() => instance;

    public void StartPortal()
    {
        foreach (PortalSetup portalSetup in portalSetup)
        {
            portalSetup.PortalInitialization();
        }
    }
}
