using Cinemachine;
using UnityEngine;

public class AimStateManager : MonoBehaviour
{

    #region Mouse
    [SerializeField] float mouseSensitivity = 1f;
    //[SerializeField] bool lockCursor = true;
    #endregion

    public Transform CameraFollowPos;
    #region Limits
    private float pitchMin = -42f;
    private float pitchMax = 20f;

    // -42 ;15
    private float yawMin = 180f;
    private float yawMax = -180f;
    #endregion

    #region Pitch and Yaw 
    float yaw, pitch;
    //[SerializeField] bool useDeltaTiming = true;
    #endregion
    void Start()
    {
        
    }

    void Update()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
    }

    private void LateUpdate()
    {
        CameraFollowPos.localEulerAngles = new Vector3(pitch, CameraFollowPos.localEulerAngles.y, CameraFollowPos.localEulerAngles.z);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, yaw, transform.eulerAngles.z);
    }
}
