using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour {
    static public FollowCam S;
    static public GameObject POI;
    public enum eView { none, slingshot, castle, both };

    [Header("Inscribed")]
    public float easing = 0.05f;
    public Vector2 minXY = Vector2.zero;
    public GameObject viewBothGO;

    [Tooltip("Drag your Slingshot GameObject here")]
    public Transform slingshotTarget;

    [Header("Dynamic")]
    private float maxFollowTime = 5f;  // Max time to follow projectile
    private float followTimer = 0f;    // Tracks how long the projectile has been followed
    public float camZ;
    public eView nextView = eView.slingshot;

    static private bool holdCamera = false;
    static private bool isCameraDelayed = false;  // Flag to check if the camera is delayed
    private float cameraDelayTime = 1.0f; // Time in seconds to delay camera movement after projectile is done

    void Awake() {
        S = this;
        camZ = this.transform.position.z;
    }

    void FixedUpdate() {
        Vector3 destination = Vector3.zero;

if (POI != null) {
    Rigidbody poiRigid = POI.GetComponent<Rigidbody>();
    followTimer += Time.fixedDeltaTime;

    // Only reset if not holding camera, not delaying, and one of the conditions is true
    if (!holdCamera && !isCameraDelayed) {
        if ((poiRigid != null && poiRigid.IsSleeping()) || followTimer >= maxFollowTime) {
            POI = null;
            SwitchView(eView.slingshot);
            followTimer = 0f;
        }
    }
}

        if (POI != null) {
            destination = POI.transform.position;
        }

        destination.x = Mathf.Max(minXY.x, destination.x);
        destination.y = Mathf.Max(minXY.y, destination.y);
        destination = Vector3.Lerp(transform.position, destination, easing);
        destination.z = camZ;

        transform.position = destination;
        Camera.main.orthographicSize = destination.y + 10;
    }

    public void SwitchView(eView newView) {
        if (newView == eView.none) {
            newView = nextView;
        }

        switch (newView) {
case eView.slingshot:
    if (slingshotTarget != null) {
        POI = slingshotTarget.gameObject;
    } else {
        POI = null; // fallback to zero if not assigned
    }
    nextView = eView.castle;
    break;
            case eView.castle:
                POI = MissionDemolition.GET_CASTLE();
                nextView = eView.both;
                break;
            case eView.both:
                POI = viewBothGO;
                nextView = eView.slingshot;
                break;
        }
    }

    public void SwitchView() {
        SwitchView(eView.none);
    }

    static public void SWITCH_VIEW(eView newView) {
        S.SwitchView(newView);
    }

    public static void SetPOI(GameObject go) {
        POI = go;
    }

    public static void HoldCamera() {
        holdCamera = true;
    }

    public static void ReleaseCamera() {
        holdCamera = false;
        POI = null;
    }

    public static void DelayedReleaseCamera(float delayTime) {
        S.StartCoroutine(S.CameraDelayCoroutine(delayTime));
    }

public void ResetFollowTimer() {
    followTimer = 0f;
}


private IEnumerator CameraDelayCoroutine(float delayTime) {
    isCameraDelayed = true;
    yield return new WaitForSeconds(delayTime);
    isCameraDelayed = false;
    POI = null;
    SWITCH_VIEW(eView.slingshot);  // 👈 Force camera back to slingshot
}
}
