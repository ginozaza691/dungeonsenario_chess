using UnityEngine;

public class MasterManager : MonoBehaviour
{
    public static MasterManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            

            DontDestroyOnLoad(this.gameObject); 
        }
    }
}