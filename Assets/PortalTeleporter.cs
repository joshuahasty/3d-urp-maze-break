using System.Collections;
using UnityEngine;

public class PortalTeleporter : MonoBehaviour {

	public Transform player;
	public Transform reciever;

	private bool playerIsOverlapping = false;
	private bool lockTriggerEnter = false;

	// Update is called once per frame
	void Update ()
	{
		if (playerIsOverlapping)
		{
			print("Player is inside overlapping");
			Vector3 portalToPlayer = player.position - transform.position;
			float dotProduct = Vector3.Dot(transform.up, portalToPlayer);

            print(player.transform.position);
            // If this is true: The player has moved across the portal
            if (dotProduct < 0f)
			{
				print("TELEPORT!!");
				// Teleport him!
				float rotationDiff = -Quaternion.Angle(transform.rotation, reciever.rotation);
				rotationDiff += 180;
				player.Rotate(Vector3.up, rotationDiff);

				Vector3 positionOffset = Quaternion.Euler(0f, rotationDiff, 0f) * portalToPlayer;
				player.position = reciever.position + positionOffset;

                print(player.transform.position);

                playerIsOverlapping = false;
				lockTriggerEnter = true;

				StartCoroutine(UnlockTriggerEnter());
            }
		}
	}

	private IEnumerator UnlockTriggerEnter()
	{
		yield return new WaitForSeconds(2f);

		lockTriggerEnter = false;
    }


    private void OnTriggerEnter(Collider other)
    {
		if (lockTriggerEnter) return;

        print("Collided with " + other.gameObject.name);
        if (other.tag == "Player")
        {
            playerIsOverlapping = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        print("Exited with " + other.gameObject.name);
        if (other.tag == "Player")
        {
            playerIsOverlapping = false;
        }
    }
}
