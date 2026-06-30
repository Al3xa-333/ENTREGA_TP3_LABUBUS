using UnityEngine;

public class JugadorPersistente : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
}