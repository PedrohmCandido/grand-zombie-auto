using UnityEngine;

public class ArmaChao : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Pega o script do personagem e manda equipar
            ControlePersonagem personagem = other.GetComponent<ControlePersonagem>();
            if (personagem != null)
            {
                personagem.EquiparArma();
                Destroy(gameObject); // remove a arma do chão
            }
        }
    }
}
