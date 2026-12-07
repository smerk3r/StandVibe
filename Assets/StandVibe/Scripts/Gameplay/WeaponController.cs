using UnityEngine;

namespace StandVibe.Gameplay
{
    public class WeaponController : MonoBehaviour
    {
        public Camera playerCamera;
        public float range = 100f;
        public float fireCooldown = 0.18f;
        private float nextFire;

        private void Update()
        {
            if (Input.GetMouseButton(0) && Time.time >= nextFire)
            {
                nextFire = Time.time + fireCooldown;
                if (playerCamera != null &&
                    Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit hit, range))
                {
                    var target = hit.collider.GetComponent<TargetDummy>();
                    if (target != null) target.OnTagged();
                }
            }
        }
    }
}
