# 🧟 Grand Zombie Auto I

## 👤 Nome do Aluno
Pedro Henrique Candido

---

## 📖 Descrição
Grand Zombie Auto I é um jogo 3D de mundo aberto inspirado no clássico GTA, desenvolvido na Unity 3D. O jogador controla um policial em uma cidade infestada de zumbis, podendo se mover pelo mapa a pé, entrar e dirigir veículos, coletar armas do chão e atirar nos inimigos.

---

## 🎮 Instruções de Jogabilidade

| Ação | Controle |
|---|---|
| Mover personagem | W A S D |
| Entrar / Sair do carro | E |
| Acelerar / Frear (no carro) | W / S |
| Virar (no carro) | A / D |
| Mudar cor do carro | T |
| Atirar | Clique esquerdo do mouse |

---

## 🎥 Vídeo de Gameplay



https://github.com/user-attachments/assets/c38d50a4-7a79-4a1c-a99b-1a8e3c87b789



---

## 📸 Prints do Jogo

### Menu Principal

<img width="1497" height="832" alt="image" src="https://github.com/user-attachments/assets/7acac3cc-21d6-4ff4-ad99-97f7fa9e787a" />

### Gameplay 1

<img width="1497" height="838" alt="image" src="https://github.com/user-attachments/assets/2a84bcc7-ee82-49ce-9acf-a4bab75aaf14" />

### Gameplay 2

<img width="1493" height="833" alt="image" src="https://github.com/user-attachments/assets/c249b1c1-8196-4465-a1a6-b0017e3cd0c3" />

---

## ⚙️ Funcionalidades Desenvolvidas

### 🎨 1. Mudança de Cor Aleatória do Carro
O jogador pode mudar a cor do carro para uma cor aleatória pressionando a tecla **T** durante a gameplay. O sistema percorre todos os renderers do carro e aplica uma nova cor gerada aleatoriamente com `Random.value` para cada canal RGB, permitindo infinitas combinações de cores sem nenhuma repetição garantida.

```csharp
private void MudarCorAleatoria()
{
    Color corAleatoria = new Color(
        Random.value, // R
        Random.value, // G
        Random.value  // B
    );

    foreach (Renderer r in renderersCarro)
    {
        r.material.color = corAleatoria;
    }
}
```

<img width="1490" height="832" alt="image" src="https://github.com/user-attachments/assets/05618e03-6f67-4185-81d2-f5c90bd31ed6" />

---

### 🔫 2. Coleta de Arma e Sistema de Tiro
O jogador pode coletar uma pistola que está no chão ao passar por cima dela. Ao coletar, a arma aparece na mão do personagem e o jogador passa a poder atirar clicando com o botão esquerdo do mouse. O tiro dispara a animação `m_pistol_shoot` e um flash de luz no cano da arma para simular o efeito visual do disparo.

**Detecção da coleta da arma no chão (`ArmaChao.cs`):**
```csharp
private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        ControlePersonagem personagem = other.GetComponent<ControlePersonagem>();
        if (personagem != null)
        {
            personagem.EquiparArma();
            Destroy(gameObject);
        }
    }
}


```
<img width="527" height="640" alt="image" src="https://github.com/user-attachments/assets/995999e6-61f9-46fd-bce3-16938e7fafb5" />

<img width="665" height="548" alt="image" src="https://github.com/user-attachments/assets/bd0eff52-7420-42cc-bfaf-688844af7b74" />

**Equipar arma e sistema de tiro com flash (`ControlePersonagem.cs`):**
```csharp
public void EquiparArma()
{
    armaNaMao.SetActive(true);
    temArma = true;
}

// No Update:
if (temArma && !GameManager.isDriving && Input.GetMouseButtonDown(0))
{
    heroi.SetTrigger("Atirar");
    StartCoroutine(FlashDeTiro());
}

private IEnumerator FlashDeTiro()
{
    flashTiro.enabled = true;
    yield return new WaitForSeconds(0.08f);
    flashTiro.enabled = false;
}
```

<img width="396" height="537" alt="image" src="https://github.com/user-attachments/assets/b4ac29cc-6852-47c4-87be-376cb5a66147" />


---

## 🛠️ Tecnologias Utilizadas
- Unity 6 (6000.3.10f1)
- C#
- Universal Render Pipeline (URP)
- Unity Input System
