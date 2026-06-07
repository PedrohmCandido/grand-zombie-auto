using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlePersonagem : MonoBehaviour
{
    [SerializeField] float speed = 5.0f;
    [SerializeField] GameObject armaNaMao;
    [SerializeField] Light flashTiro;
    
    private Animator heroi;
    private Carro carroProximo = null;
    private Carro carroAtual = null;
    private bool temArma = false;
    private AudioSource somTiro;

    void Start()
    {
        speed = 5.0f;
        heroi = GetComponent<Animator>();
        if (flashTiro != null) flashTiro.enabled = false; // garante que começa apagada
        somTiro = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressionado!");
            Debug.Log("isDriving: " + GameManager.isDriving);
            Debug.Log("carroAtual: " + carroAtual);

            if (GameManager.isDriving && carroAtual != null)
            {
                Debug.Log("Tentando sair do carro...");
                Vector3 posicaoSaida = carroAtual.transform.position + carroAtual.transform.right * 2f;
                carroAtual.SairDoCarro(transform, posicaoSaida);
                carroAtual = null;
            }
            else if (carroProximo != null)
            {
                Debug.Log("Entrando no carro...");
                carroAtual = carroProximo;
                carroAtual.EntrarNoCarro(transform);
            }
            else
            {
                Debug.Log("Nenhuma condição atendida! isDriving=" + GameManager.isDriving + " carroAtual=" + carroAtual + " carroProximo=" + carroProximo);
            }
        }

        // Atirar com clique esquerdo do mouse
        if (temArma && !GameManager.isDriving && Input.GetMouseButtonDown(0))
        {
            heroi.SetTrigger("Atirar");
            StartCoroutine(FlashDeTiro());
            somTiro.Play();
            Debug.Log("Atirando!");
        }

        if (GameManager.isDriving) return;

        bool movendo = false;

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed);
            movendo = true;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(-1 * Vector3.forward * Time.deltaTime * speed);
            movendo = true;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(0, -1, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(0, 1, 0);
        }

        heroi.SetBool("Correndo", movendo);
        heroi.SetBool("Parado", !movendo);
    }

    private IEnumerator FlashDeTiro()
    {
        flashTiro.intensity = 10000f;
        flashTiro.enabled = true;
        yield return new WaitForSeconds(0.15f);
        flashTiro.enabled = false;
        flashTiro.intensity = 0f;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Carro"))
        {
            carroProximo = other.GetComponentInParent<Carro>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Carro"))
        {
            carroProximo = null;
        }
    }

    public void EquiparArma()
    {
        armaNaMao.SetActive(true);
        temArma = true;
        Debug.Log("Arma equipada!");
    }
}