using UnityEngine;

public class SomPersistente : MonoBehaviour
{
    private static SomPersistente instancia;
    private AudioSource audioSource;

    void Awake()
    {
        // Garante que só existe um na cena
        if (instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject); // persiste entre cenas
        audioSource = GetComponent<AudioSource>();
    }

    public void TocarSom()
    {
        audioSource.Play();
    }
}