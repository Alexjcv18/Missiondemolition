using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slingshot : MonoBehaviour {
    private MissionDemolition missionDemolition;
    [Header("Inscribed")]
    public GameObject projectilePrefab;
    public float velocityMult = 10f;
    public GameObject projLinePrefab;

    [Header("Dynamic")]
    public GameObject launchPoint;
    public Vector3 launchPos;
    public GameObject projectile;
    public bool aimingMode;

    public bool useExplosiveProjectile = false; // Toggle for projectile type

    private LineRenderer lineRenderer;
    private Transform leftBand, rightBand;

    void Awake() {
        Transform launchPointTrans = transform.Find("LaunchPoint");
        if (launchPointTrans == null) {
            Debug.LogError("LaunchPoint not found in Slingshot");
            return;
        }
        launchPoint = launchPointTrans.gameObject;
        launchPoint.SetActive(false);
        launchPos = launchPointTrans.position;

        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;

        leftBand = transform.Find("LeftBand");
        rightBand = transform.Find("RightBand");

        missionDemolition = FindObjectOfType<MissionDemolition>();
    }

    void OnMouseEnter() {
        launchPoint.SetActive(true);
    }

    void OnMouseExit() {
        launchPoint.SetActive(false);
    }

    void OnMouseDown() {
        if (!GameManager.Instance || Time.timeScale == 0f) return;
        aimingMode = true;

        // Instantiate a Projectile
        projectile = Instantiate(projectilePrefab);
        projectile.transform.position = launchPos;
        projectile.GetComponent<Rigidbody>().isKinematic = true;

        // Set the projectile type
        Projectile projScript = projectile.GetComponent<Projectile>();
        if (projScript != null) {
            projScript.SetType(useExplosiveProjectile ? ProjectileType.Explosive : ProjectileType.Normal);
           if (missionDemolition != null) {
                missionDemolition.SetProjectileTypeText(useExplosiveProjectile ? ProjectileType.Explosive : ProjectileType.Normal);
            } 
        }

        lineRenderer.enabled = true;
    }

    void Update() {
        // Toggle projectile type with E key
        if (Input.GetKeyDown(KeyCode.E)) {
            useExplosiveProjectile = !useExplosiveProjectile;
            Debug.Log("Projectile type: " + (useExplosiveProjectile ? "Explosive" : "Normal"));

            if (missionDemolition != null) {
                missionDemolition.SetProjectileTypeText(useExplosiveProjectile ? ProjectileType.Explosive : ProjectileType.Normal);
            }
        }

        if (!aimingMode) return;

        Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        Vector3 mouseDelta = mousePos3D - launchPos;

        float maxMagnitude = this.GetComponent<SphereCollider>().radius;
        if (mouseDelta.magnitude > maxMagnitude) {
            mouseDelta.Normalize();
            mouseDelta *= maxMagnitude;
        }

        Vector3 projPos = launchPos + mouseDelta;
        projectile.transform.position = projPos;

        UpdateRubberBand(projPos);

        if (Input.GetMouseButtonUp(0)) {
            aimingMode = false;
            Rigidbody projRB = projectile.GetComponent<Rigidbody>();
            projRB.isKinematic = false;
            projRB.collisionDetectionMode = CollisionDetectionMode.Continuous;
            projRB.linearVelocity = -mouseDelta * velocityMult;

            FollowCam.SWITCH_VIEW(FollowCam.eView.slingshot);
            FollowCam.POI = projectile;
            FollowCam.S.ResetFollowTimer();

            Instantiate(projLinePrefab, projectile.transform);
            projectile = null;

            MissionDemolition.SHOT_FIRED();

            lineRenderer.enabled = false;
        }
    }

    void UpdateRubberBand(Vector3 projPos) {
        if (lineRenderer != null) {
            lineRenderer.SetPosition(0, leftBand.position);
            lineRenderer.SetPosition(1, projPos);
        }
    }
}
