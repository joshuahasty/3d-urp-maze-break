using System.Collections.Generic;
using UnityEngine;
using DamianGonzalez.Portals;
using FishNet.Object;
using FishNet.Serializing;
using static CustomerSerializer;

//this script is not part of the portals system, it's only for the demo scene,
//only to provide shooting in order to ilustrate how portals can "teleport" raycasts
//and camera shake, just for dramatic effect when shooting

namespace DamianGonzalez {
    public class ShootBullets : NetworkBehaviour {

        public enum WhichButton { LeftClick, RightClick };
        [SerializeField] public WhichButton button;
        [SerializeField] public Transform objectFromWhichToShoot;

        //shooting
        [SerializeField] public GameObject prefabShotSound;
        [SerializeField] public GameObject prefabBulletHole;
        [SerializeField] public GameObject prefabBulletStream;
        Transform recycleBin;
        [SerializeField] Material simpleMaterial;
        [SerializeField] Material laserMaterial;
        [SerializeField] public Vector3 startOffset = new Vector3(.01f, -.001f, .5f);
        [SerializeField] public Color colorNormalRay = Color.white;
        [SerializeField] public Color colorTeleportedRay = Color.yellow;
        [SerializeField] public LayerMask layerMask = 1; //just "default"

        //camera shake
        public float shakeMagnitude = 0;
        public float shakeSpeed = .95f;

        private LineRenderer laser;

        void Start() {
            recycleBin = (GameObject.Find("recycle bin") ?? new GameObject("recycle bin")).transform;
            if (objectFromWhichToShoot == null) objectFromWhichToShoot = transform;

            laser = gameObject.AddComponent<LineRenderer>();
        }

        void Update() {
            if (!IsOwner) return;

            if (button == WhichButton.LeftClick && Input.GetMouseButtonDown(0))  Shoot();
            if (button == WhichButton.RightClick && Input.GetMouseButtonDown(1)) Shoot();
        }

        void FixedUpdate()
        {
            if (!IsOwner) return;

            shakeMagnitude *= shakeSpeed;
        }
        void LateUpdate()
        { //after the update of FPS controller
            if (!IsOwner) return;

            if (shakeMagnitude > 0.01f) {
                transform.Rotate(
                    UnityEngine.Random.Range(-shakeMagnitude / 2, shakeMagnitude / 2),
                    UnityEngine.Random.Range(-shakeMagnitude / 2, shakeMagnitude / 2),
                    UnityEngine.Random.Range(-shakeMagnitude / 2, shakeMagnitude / 2)
                );
            }

            // display ray

            if (PortalRaycast.Raycast(
                objectFromWhichToShoot.TransformPoint(startOffset),      //from
                transform.forward,                                       //direction
                out RaycastHit lastHit,
                out List<RayInfo> subRays,
                layerMask
            ))
            {
                //and we can use lastHit the same as in Physics.Raycast

                PortalEvents.rayThroughPortals?.Invoke(transform.position, lastHit.point, subRays);

                Vector3 lastDirection = subRays[subRays.Count - 1].infoData.direction;

                List<RayInfoData> rayInfoDataList = new();
                subRays.ForEach(r => rayInfoDataList.Add(r.infoData));

                bool rayTeleported = (rayInfoDataList.Count == 1);

                foreach (RayInfoData r in rayInfoDataList)
                {
                    laser.startWidth = .01f; //.0005f;
                    laser.endWidth = .01f;
                    laser.startColor = Color.white;
                    laser.endColor = Color.white;
                    laser.material = laserMaterial;

                    laser.SetPosition(0, r.from);
                    laser.SetPosition(1, r.point);
                    laser.material.color = rayTeleported ? colorTeleportedRay : colorNormalRay;
                }
            }
            else
            {
                laser.SetPositions(
                    new Vector3[] {
                        objectFromWhichToShoot.TransformPoint(startOffset), objectFromWhichToShoot.TransformPoint(startOffset) + transform.forward * 10f
                    });
            }
        }


        void Shoot() {

            CameraShake(.2f);


            //check if we hit something

            /* 
             * Instead of using Physics.Raycast,
             * we'll use portal's own method for raycasting, 
             * whose syntaxis is nearly identical
             * 
             * see documentation for more info: www.damian-gonzalez.com/portals
            */


            if (PortalRaycast.Raycast(
                objectFromWhichToShoot.TransformPoint(startOffset),      //from
                transform.forward,                                       //direction
                out RaycastHit lastHit,
                out List<RayInfo> subRays,
                layerMask
            )) {
                //and we can use lastHit the same as in Physics.Raycast

                PortalEvents.rayThroughPortals?.Invoke( transform.position, lastHit.point, subRays);

                Vector3 lastDirection = subRays[subRays.Count - 1].infoData.direction;

                List<RayInfoData> rayInfoDataList = new();
                subRays.ForEach(r => rayInfoDataList.Add(r.infoData));

                SpawnBullet(prefabBulletHole, lastHit.point, lastHit.normal, lastHit.transform, lastDirection, rayInfoDataList);

                //add force to the hit object (if has rigidbody)
                if (lastHit.transform.TryGetComponent(out Rigidbody rb)) {
                    rb.AddForceAtPosition(lastDirection * 3f, lastHit.point, ForceMode.Impulse);
                }

                //did player shoot himself? (those damn portals!)
                if (lastHit.transform == transform.parent || lastHit.transform.CompareTag("Player")) {
                    CameraShake(10f); //giant shake
                    DamageUI.inst.DamageNow(); //blood stains in camera
                }

            }
        }

        [ServerRpc(RequireOwnership = true)]
        public void SpawnBullet(
            GameObject prefabBulletHole,
            Vector3 lastHitPoint,
            Vector3 lastHitNormal,
            Transform lastHitTransform,
            Vector3 lastDirection,
            List<RayInfoData> subRays)
        {
            //bullet hole
            GameObject hole;

            hole = Instantiate(prefabBulletHole);

            Destroy(hole, 3f);
            Spawn(hole);

            List<ObserverRayData> rayInfoDataList = new();

            //draw rays
            foreach (RayInfoData subRay in subRays)
            {
                //instantiate
                GameObject trace = Instantiate(prefabBulletStream);
                Destroy(trace, 3f);
                Spawn(trace);

                ObserverRayData t = new()
                {
                    trace = trace,
                    subRay = subRay
                };

                rayInfoDataList.Add(t);
            }

            DisplayRay(hole,
                lastHitPoint,
                lastHitNormal,
                lastHitTransform,
                lastDirection,
                rayInfoDataList);
        }

        [ObserversRpc]
        public void DisplayRay(
            GameObject hole,
            Vector3 lastHitPoint,
            Vector3 lastHitNormal,
            Transform lastHitTransform,
            Vector3 lastDirection,
            List<ObserverRayData> objs)
        {

            bool rayTeleported = (objs.Count == 1);

            // rays
            foreach (ObserverRayData d in objs)
            {
                //trace.transform.SetParent(recycleBin);
                LineRenderer lr = d.trace.GetComponentInChildren<LineRenderer>();
                lr.startWidth = .01f; //.0005f;
                lr.endWidth = .01f;
                lr.startColor = Color.white;
                lr.endColor = Color.white;
                lr.material = simpleMaterial;

                lr.SetPosition(0, d.subRay.from);
                lr.SetPosition(1, d.subRay.point);
                lr.material.color = rayTeleported ? colorTeleportedRay : colorNormalRay;
            }

            hole.name = "bullet hole";
            hole.transform.SetParent(null);

            hole.transform.position = lastHitPoint - lastDirection * 0.001f;
            hole.transform.rotation = Quaternion.FromToRotation(Vector3.forward, lastHitNormal);
            hole.transform.SetParent(lastHitTransform, true);

            NewShootSound();
        }

        void CameraShake(float magnitude) {
            shakeMagnitude = magnitude;
        }

        GameObject NewShootSound() {
            GameObject sound;
                sound = Instantiate(prefabShotSound, recycleBin); //auto play
                sound.name = "shoot sound";
                sound.GetComponent<AudioSource>().Play();
            return sound;
        }
    }
}

public static class CustomerSerializer
{
    public static void WriteRayInfoData(this Writer writer, RayInfoData rayInfoData)
    {
        writer.WriteVector3(rayInfoData.from);
        writer.WriteVector3(rayInfoData.direction);
        writer.WriteVector3(rayInfoData.point);
        writer.WriteBoolean(rayInfoData.didHit);
        writer.WriteString(rayInfoData.portalId);
    }

    public static RayInfoData ReadRayInfoData(this Reader reader) {
        
        return new()
        {
            from = reader.ReadVector3(),
            direction = reader.ReadVector3(),
            point = reader.ReadVector3(),
            didHit = reader.ReadBoolean(),
            portalId = reader.ReadString(),
        };
    }

    public static void WriteObserverRayData(this Writer writer, ObserverRayData value)
    {
        writer.WriteGameObject(value.trace);
        writer.WriteRayInfoData(value.subRay);
    }

    public static ObserverRayData ReadObserverRayData(this Reader reader)
    {

        return new()
        {
            trace = reader.ReadGameObject(),
            subRay = reader.ReadRayInfoData()
        };
    }

    public struct ObserverRayData
    {
        public GameObject trace;
        public RayInfoData subRay;
    }
}