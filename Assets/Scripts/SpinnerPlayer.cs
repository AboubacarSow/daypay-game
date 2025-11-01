using UnityEngine;

public class SpinnerPlayer : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
   
}
