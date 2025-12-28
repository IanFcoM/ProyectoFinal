using UnityEngine;

public class ObjectPersistence : MonoBehaviour
{
void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
