using UnityEngine;

public class Restos : MonoBehaviour
{
    [Header("Referências")]
    public Transform elian;
    public Animator animator;
    public Transform pontoA;
    public Transform pontoB;

    [Header("Movimento")]
    public float velocidade = 2.5f;

    [Header("Área de Detecção")]
    public float alturaDeteccao = 3f;

    private bool indoParaB = true;
    private bool morto;
    private bool recebendoDano;

    void Update()
    {
        if (morto || recebendoDano || elian == null)
            return;

        if (ElianEstaNaArea())
        {
            SeguirElian();
        }
        else
        {
            Patrulhar();
        }
    }

    bool ElianEstaNaArea()
    {
        if (pontoA == null || pontoB == null)
            return false;

        float limiteEsquerdo =
            Mathf.Min(pontoA.position.x, pontoB.position.x);

        float limiteDireito =
            Mathf.Max(pontoA.position.x, pontoB.position.x);

        float centroY =
            (pontoA.position.y + pontoB.position.y) / 2f;

        float limiteInferior =
            centroY - alturaDeteccao / 2f;

        float limiteSuperior =
            centroY + alturaDeteccao / 2f;

        return
            elian.position.x >= limiteEsquerdo &&
            elian.position.x <= limiteDireito &&
            elian.position.y >= limiteInferior &&
            elian.position.y <= limiteSuperior;
    }

    void Patrulhar()
    {
        animator.SetBool("Andando", true);

        Transform destino =
            indoParaB ? pontoB : pontoA;

        float direcao =
            destino.position.x > transform.position.x
            ? 1f
            : -1f;

        transform.position += new Vector3(
            direcao * velocidade * Time.deltaTime,
            0f,
            0f
        );

        Virar(direcao);

        if (Mathf.Abs(
            transform.position.x -
            destino.position.x
        ) < 0.1f)
        {
            indoParaB = !indoParaB;
        }
    }

    void SeguirElian()
    {
        animator.SetBool("Andando", true);

        float direcao =
            elian.position.x > transform.position.x
            ? 1f
            : -1f;

        transform.position += new Vector3(
            direcao * velocidade * Time.deltaTime,
            0f,
            0f
        );

        Virar(direcao);
    }

    void Virar(float direcao)
    {
        SpriteRenderer sprite =
            GetComponent<SpriteRenderer>();

        if (sprite != null)
        {
            sprite.flipX = direcao > 0;
        }
    }

    public void IniciarDano()
    {
        recebendoDano = true;
        animator.SetBool("Andando", false);
    }

    public void FinalizarDano()
    {
        recebendoDano = false;
    }

    public void Morrer()
    {
        morto = true;
        animator.SetBool("Andando", false);
    }

    private void OnDrawGizmosSelected()
    {
        if (pontoA == null || pontoB == null)
            return;

        float centroX =
            (pontoA.position.x + pontoB.position.x) / 2f;

        float centroY =
            (pontoA.position.y + pontoB.position.y) / 2f;

        float largura =
            Mathf.Abs(pontoB.position.x - pontoA.position.x);

        Gizmos.DrawWireCube(
            new Vector3(centroX, centroY, 0f),
            new Vector3(largura, alturaDeteccao, 0f)
        );
    }
}