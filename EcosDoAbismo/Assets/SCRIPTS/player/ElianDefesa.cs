using UnityEngine;
using System.Collections;

public class ElianDefesa : MonoBehaviour
{
    private Animator animator;
    private ElianMovimento movimento;
    private ElianAtaque ataque;

    private bool defendendo = false;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("Impacto do Escudo")]
    public float forcaKnockbackEscudo = 3f;

    [Min(0.02f)]
    public float tempoKnockbackEscudo = 0.15f;

    private Coroutine rotinaImpactoEscudo;

    [Header("Escudo")]
    public int vidaMaximaEscudo = 50;
    private int vidaEscudo;

    [Header("Quebra do Escudo")]
    public int danoAoQuebrar = 5;

    [Header("Recarga do Escudo")]
    public float tempoRecargaEscudo = 3f;
    private bool escudoDisponivel = true;

    [Header("Audio - Escudo")]
    public AudioSource audioEscudo;
    public AudioClip somBloqueio;

    void Start()
    {
        animator = GetComponent<Animator>();
        movimento = GetComponent<ElianMovimento>();
        ataque = GetComponent<ElianAtaque>();

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        vidaEscudo = vidaMaximaEscudo;
    }

    void Update()
    {
        if (ControlesElian.Pressionou(ComandoElian.Defender))
        {
            IniciarDefesa();
        }

        if (defendendo &&
            !ControlesElian.Segurando(ComandoElian.Defender))
        {
            FinalizarDefesa();
        }
    }

    void IniciarDefesa()
    {
        if (!escudoDisponivel)
        {
            return;
        }

        // CANCELA O COMBO ANTES DE ENTRAR NA DEFESA
        if (ataque != null &&
            ataque.EstaNoCombo())
        {
            ataque.CancelarComboPorDefesa();
        }

        defendendo = true;

        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

        movimento.podeMover = false;

        animator.SetFloat("velocidade", 0);

        animator.ResetTrigger("Atacar");
        animator.ResetTrigger("Ataque2");
        animator.ResetTrigger("Ataque3");

        animator.SetBool("Defendendo", true);
    }

    void FinalizarDefesa()
    {
        if (rotinaImpactoEscudo != null)
        {
            CancelarImpactoEscudo();
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        defendendo = false;

        animator.SetBool("Defendendo", false);

        movimento.podeMover = true;
    }

    public int ReceberDanoEscudo(int dano)
    {
        return ReceberDanoEscudo(dano, null);
    }

    public int ReceberDanoEscudo(int dano, float? direcaoEmpurrao)
    {
        if (!defendendo)
        {
            return dano;
        }

        if (audioEscudo != null && somBloqueio != null)
        {
            audioEscudo.PlayOneShot(somBloqueio);
        }

        ReceberImpactoEscudo(direcaoEmpurrao);

        vidaEscudo -= dano;

        if (vidaEscudo > 0)
        {
            animator.SetTrigger("ImpactoEscudo");

            Debug.Log(
                "Vida do escudo: " + vidaEscudo
            );

            return 0;
        }

        vidaEscudo = 0;

        Debug.Log("Escudo quebrado!");

        QuebrarDefesa();

        return danoAoQuebrar;
    }

    public void ReceberImpactoEscudo()
    {
        ReceberImpactoEscudo(null);
    }

    private void ReceberImpactoEscudo(float? direcaoEmpurrao)
    {
        if (!defendendo)
            return;

        CancelarImpactoEscudo();

        float direcao = spriteRenderer.flipX ? 1f : -1f;

        if (direcaoEmpurrao.HasValue)
        {
            float valor = direcaoEmpurrao.Value;
            direcao = Mathf.Abs(valor) < 0.001f
                ? 0f
                : Mathf.Sign(valor);
        }

        rb.linearVelocity = new Vector2(
            direcao * forcaKnockbackEscudo,
            rb.linearVelocity.y
        );

        rotinaImpactoEscudo = StartCoroutine(EncerrarImpactoEscudo());
    }

    private IEnumerator EncerrarImpactoEscudo()
    {
        yield return new WaitForSeconds(
            Mathf.Max(0.02f, tempoKnockbackEscudo)
        );

        rotinaImpactoEscudo = null;

        if (defendendo)
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    // Cancela apenas o temporizador, sem interromper outro empurrao.
    public void CancelarImpactoEscudo()
    {
        if (rotinaImpactoEscudo == null)
            return;

        StopCoroutine(rotinaImpactoEscudo);
        rotinaImpactoEscudo = null;
    }

    public void QuebrarDefesa()
    {
        if (rotinaImpactoEscudo != null)
        {
            CancelarImpactoEscudo();
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        defendendo = false;
        escudoDisponivel = false;

        animator.SetBool("Defendendo", false);

        movimento.podeMover = true;

        StartCoroutine(
            RecarregarEscudo()
        );
    }

    IEnumerator RecarregarEscudo()
    {
        yield return new WaitForSeconds(
            tempoRecargaEscudo
        );

        vidaEscudo = vidaMaximaEscudo;
        escudoDisponivel = true;

        Debug.Log("Escudo recuperado!");
    }

    public bool EstaDefendendo()
    {
        return defendendo;
    }
}