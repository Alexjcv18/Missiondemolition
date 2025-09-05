using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Projectile type definition
public enum ProjectileType {
    Normal,
    Explosive
}

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour {
    static List<Projectile> PROJECTILES = new List<Projectile>();

    [SerializeField]
    private bool _awake = true;
    public bool awake {
        get { return _awake; }
        private set { _awake = value; }
    }

    [SerializeField]
    private ProjectileType projectileType = ProjectileType.Normal;

    [SerializeField]
    private float explosionRadius = 5f;

    [SerializeField]
    private float explosionForce = 700f;

    [SerializeField]
    private GameObject explosionEffectPrefab;

    private Rigidbody rigid;

    void Start() {
        rigid = GetComponent<Rigidbody>();
        awake = true;
        PROJECTILES.Add(this);
    }

void OnCollisionEnter(Collision collision) {
    if (!awake) return;

    if (projectileType == ProjectileType.Explosive) {
        Explode();
    } else {
        // For normal projectiles, delay camera release manually
        StartCoroutine(NormalImpactCameraReset());
    }

    awake = false;
}

IEnumerator NormalImpactCameraReset() {
    yield return new WaitForSeconds(1.0f);
    FollowCam.SWITCH_VIEW(FollowCam.eView.slingshot);
}



    void Explode() {
        Debug.Log("Explosion triggered!");

        // Hold camera during the explosion
        FollowCam.HoldCamera();

        // Visual effect
        if (explosionEffectPrefab != null) {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // Explosion physics
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearby in colliders) {
            Rigidbody rb = nearby.GetComponent<Rigidbody>();
            if (rb != null && rb != rigid) {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }

        // Hide projectile after explosion and delay the camera reset
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        rigid.isKinematic = true;

        // Delay the destruction and camera reset
        StartCoroutine(DelayedDestroy());
    }

    // Coroutine to delay the destruction of the projectile and camera reset
    IEnumerator DelayedDestroy() {
        yield return new WaitForSeconds(1.0f);  // Duration of explosion effect (adjust if needed)
        
       // Detach the ProjectileLine so it isn't destroyed
ProjectileLine line = GetComponentInChildren<ProjectileLine>();
if (line != null) {
    line.transform.SetParent(null);
} 
        // Release the camera after delay
        FollowCam.DelayedReleaseCamera(1.0f); // Adjust delay time as needed
        Destroy(gameObject);  // Destroy projectile after the effect
    }

    private void OnDestroy() {
        PROJECTILES.Remove(this);
    }

    public static void DESTROY_PROJECTILES() {
        foreach (Projectile p in PROJECTILES) {
            if (p != null) {
                Destroy(p.gameObject);
            }
        }
        PROJECTILES.Clear();
    }

    public void SetType(ProjectileType type) {
        this.projectileType = type;
        Debug.Log("Projectile received type: " + projectileType);
    }
}
