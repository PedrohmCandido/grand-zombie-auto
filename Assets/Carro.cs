using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carro : MonoBehaviour
{
    [SerializeField] WheelCollider RodaTraseiraDireita;
    [SerializeField] WheelCollider RodaFrenteDireita;
    [SerializeField] WheelCollider RodaFrenteEsquerda;
    [SerializeField] WheelCollider RodaTraseiraEsquerda;
    [SerializeField] Renderer[] renderersCarro;

    public float aceleracao = 500f;
    public float freio = 300f;
    public float anguloTorque = 15f;

    private float aceleracaoAtual = 0f;
    private float freioAtual = 0f;
    private float anguloTorqueAtual = 0f;

    private Transform personagemDentro = null;
    private AudioSource somBatida;

    private void Start()
    {
        somBatida = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (GameManager.isDriving && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Saindo do carro...");
            Vector3 posicaoSaida = transform.position + transform.right * 2f;
            SairDoCarro(personagemDentro, posicaoSaida);
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            MudarCorAleatoria();
        }
    }

    private void FixedUpdate()
    {
        if (!GameManager.isDriving)
        {
            RodaFrenteDireita.motorTorque = 0f;
            RodaFrenteEsquerda.motorTorque = 0f;
            RodaFrenteDireita.steerAngle = 0f;
            RodaFrenteEsquerda.steerAngle = 0f;
            RodaFrenteDireita.brakeTorque = freio;
            RodaFrenteEsquerda.brakeTorque = freio;
            RodaTraseiraDireita.brakeTorque = freio;
            RodaTraseiraEsquerda.brakeTorque = freio;
            return;
        }

        aceleracaoAtual = aceleracao * Input.GetAxis("Vertical");
        RodaFrenteDireita.motorTorque = aceleracaoAtual;
        RodaFrenteEsquerda.motorTorque = aceleracaoAtual;

        anguloTorqueAtual = anguloTorque * Input.GetAxis("Horizontal");
        RodaFrenteDireita.steerAngle = anguloTorqueAtual;
        RodaFrenteEsquerda.steerAngle = anguloTorqueAtual;

        if (Input.GetKey(KeyCode.Space))
            freioAtual = freio;
        else
            freioAtual = 0f;

        RodaFrenteDireita.brakeTorque = freioAtual;
        RodaFrenteEsquerda.brakeTorque = freioAtual;
        RodaTraseiraDireita.brakeTorque = freioAtual;
        RodaTraseiraEsquerda.brakeTorque = freioAtual;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Ignora colisão com o chão
        if (collision.gameObject.CompareTag("Ground")) return;

        // Toca o som só se a batida for forte o suficiente
        float forca = collision.relativeVelocity.magnitude;
        if (forca > 2f)
        {
            somBatida.Play();
            Debug.Log("Batida! Força: " + forca);
        }
    }

    public void EntrarNoCarro(Transform personagem)
    {
        personagemDentro = personagem;
        GameManager.isDriving = true;
        personagem.gameObject.SetActive(false);
        Debug.Log("Entrou no carro!");
    }

    public void SairDoCarro(Transform personagem, Vector3 posicaoSaida)
    {
        GameManager.isDriving = false;

        Vector3 posicaoAcima = new Vector3(posicaoSaida.x, posicaoSaida.y + 10f, posicaoSaida.z);

        if (Physics.Raycast(posicaoAcima, Vector3.down, out RaycastHit hit, 20f))
        {
            posicaoSaida = hit.point;
            Debug.Log("Chão encontrado em: " + hit.point);
        }
        else
        {
            Debug.Log("Chão não encontrado, usando posição padrão");
        }

        personagem.position = posicaoSaida;
        personagem.gameObject.SetActive(true);
        personagemDentro = null;
        Debug.Log("Saiu do carro!");
    }

    private void MudarCorAleatoria()
    {
        Color corAleatoria = new Color(
            Random.value,
            Random.value,
            Random.value
        );

        foreach (Renderer r in renderersCarro)
        {
            r.material.color = corAleatoria;
        }

        Debug.Log("Cor mudada para: " + corAleatoria);
    }
}