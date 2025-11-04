using UnityEngine;

    public class CamManager : MonoBehaviour
    {
        #region Mouse
        [SerializeField] float mouseSensitivity = 1f;
        //[SerializeField] bool lockCursor = true;
        #endregion
        public Transform CameraFollowPos;
        //public AxisState xAxis, yAxis; 
        #region Limits
        private float pitchMin = -80f;
        private float pitchMax = 80f;
        #endregion

        #region Pitch and Yaw 

        float yaw, pitch;
        //[SerializeField] bool useDeltaTiming = true;
        #endregion

       
        void Start()
        {
            //TODO:Set cursor invisible
            //if (lockCursor)
            //{
            //    Cursor.lockState = CursorLockMode.Locked;
            //    Cursor.visible = false;
            //}
            
        }

        // Update is called once per frame
        void Update()
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);


            //Vector2 screenCenter = new(Screen.width / 2f, Screen.height / 2f);
            //Ray ray = Camera.main.ScreenPointToRay(screenCenter);
            //if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, AimMask))
            //{
            //    Vector3 targetPoint = hit.point;
            //    AimPosition.position = Vector3.Lerp(AimPosition.position, targetPoint, AimSmoothSpeed * Time.deltaTime);

            //    //Vector3 lookDirection = targetPoint - transform.position;
            //    //lookDirection.y = 0f;
            //    //if (lookDirection.magnitude > 0.1f)
            //    //{
            //    //    Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            //    //    transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, AimSmoothSpeed * Time.deltaTime);
            //    //}
            //}


        }
        private void LateUpdate()
        {
            CameraFollowPos.localEulerAngles = new Vector3(pitch, CameraFollowPos.localEulerAngles.y, CameraFollowPos.localEulerAngles.z);
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, yaw, transform.eulerAngles.z);


        }

    }
