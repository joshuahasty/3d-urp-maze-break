using System.Collections.Generic;
using UnityEngine;
using DamianGonzalez.Portals;
using FishNet.Object;
using FishNet.Managing.Object;

//this script is not part of the portals system, it's only for the demo scene,
//only to ilustrate how other object can (or can't) cross portals

namespace DamianGonzalez {

    public class ShootBalls : NetworkBehaviour {
        public enum WhichButton { LeftClick, RightClick };
        [SerializeField] public WhichButton button;

        [SerializeField] public GameObject prefabBallParent;
        [SerializeField] public float shortThrowForce = 100f;
        [SerializeField] public int maxAmount = 10;

        public Transform recycleBin;

        [SerializeField] public Transform objectFromWhichToShoot;
        [SerializeField] public Vector3 positionOffset = new Vector3(0, .5f, 1f);

        private void Start() {
            recycleBin = (GameObject.Find("recycle bin") ?? new GameObject("recycle bin")).transform;
            if (objectFromWhichToShoot == null) objectFromWhichToShoot = transform.parent;
        }

        void Update() {

            if (!IsOwner) return;

            if (button == WhichButton.LeftClick && Input.GetMouseButtonDown(0) ||
                button == WhichButton.RightClick && Input.GetMouseButtonDown(1))
            {
                float force = shortThrowForce;
                if (Input.GetKey(KeyCode.LeftShift)) force *= 2.5f;
                if (Input.GetKey(KeyCode.LeftControl)) force *= .2f;

                ThrowProjectile(prefabBallParent, recycleBin, force, this);
            }
        }

        [ServerRpc]
        void ThrowProjectile(GameObject prefabBall, Transform recycleBin, float force, ShootBalls script) {
            //new projectile slightly in front of player
            GameObject projectile;

            //instantiate
            projectile = Instantiate(
                prefabBall,
                script.objectFromWhichToShoot.TransformPoint(script.positionOffset),
                transform.rotation
            );

            projectile.name = "ball";
            
            //random color
            projectile.GetComponentInChildren<MeshRenderer>().material.color = Random.ColorHSV();

            Destroy(projectile, 5f);
            Spawn(projectile);

            ObsThrowProjectile(projectile, force, script);
        }

        [ObserversRpc]
        void ObsThrowProjectile(GameObject projectile, float force, ShootBalls script)
        {
            //reposition
            Rigidbody rb = projectile.GetComponentInChildren<Rigidbody>();
            rb.velocity = Vector3.zero;
            projectile.SetActive(false);
            projectile.SetActive(true);

            //add force
            rb.velocity = Vector3.zero;
            rb.AddForce(script.transform.forward * force, ForceMode.Impulse);

            Debug.Log(projectile.transform.position);

            // Both ball and character have gravity script? Make them match
            CustomGravity ballGr = projectile.GetComponentInChildren<CustomGravity>();

            if (ballGr != null)
            {
                if (script.transform.parent.TryGetComponent(out CustomGravity playerGr))
                {
                    ballGr.down = playerGr.down;
                    rb.useGravity = false;
                }
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(objectFromWhichToShoot.TransformPoint(positionOffset), .5f);
        }
    }
}