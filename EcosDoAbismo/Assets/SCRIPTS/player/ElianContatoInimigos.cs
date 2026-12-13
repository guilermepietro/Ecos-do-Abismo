using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent]
[RequireComponent(
    typeof(ElianVida),
    typeof(ElianMovimento),
    typeof(Rigidbody2D)
)]
public class ElianContatoInimigos : MonoBehaviour
{
    [Header("Dano por contato superior")]
    [Min(1)]
    public int dano = 5;

    [Min(0.02f)]
    public float tempoTolerancia = 0.6f;

    public bool ignorarEscudo = true;

    [Header("Deteccao")]
    [Range(0.1f, 1f)]
    public float normalMinima = 0.65f;

    [Range(0.05f, 0.45f)]
    public float faixaInferior = 0.25f;

    private ElianVida vida;
    private ElianMovimento movimento;
    private ElianColeta coleta;
    private Collider2D colisorElian;

    private readonly List<ContactPoint2D> contatos =
        new List<ContactPoint2D>(16);

    private Transform inimigoAtual;

    private float tempoApoiado;

    private void Awake()
    {
        vida = GetComponent<ElianVida>();
        movimento = GetComponent<ElianMovimento>();
        coleta = GetComponent<ElianColeta>();

        Collider2D[] colisores =
            GetComponents<Collider2D>();

        foreach (Collider2D colisor in colisores)
        {
            if (!colisor.isTrigger)
            {
                colisorElian = colisor;
                break;
            }
        }

        if (colisorElian == null)
        {
            Debug.LogWarning(
                "ElianContatoInimigos: " +
                "collider fisico nao encontrado.",
                this
            );

            enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (vida.EstaMorto ||
            movimento.EstaDashando ||
            !colisorElian.enabled ||
            (coleta != null && coleta.MenuViagemAberto))
        {
            ZerarContato();
            return;
        }

        Collider2D apoio =
            EncontrarApoio(out Transform inimigo);

        if (apoio == null)
        {
            ZerarContato();
            return;
        }

        if (inimigoAtual != inimigo)
        {
            inimigoAtual = inimigo;
            tempoApoiado = 0f;
        }

        tempoApoiado += Time.fixedDeltaTime;

        if (tempoApoiado < tempoTolerancia)
            return;

        tempoApoiado = 0f;

        float centroElian =
            colisorElian.bounds.center.x;

        Bounds limites = apoio.bounds;

        float distanciaEsquerda = Mathf.Abs(
            centroElian - limites.min.x
        );

        float distanciaDireita = Mathf.Abs(
            limites.max.x - centroElian
        );

        float direcao =
            distanciaEsquerda < distanciaDireita
                ? -1f
                : 1f;

        vida.ReceberDanoContato(
            dano,
            direcao,
            ignorarEscudo
        );
    }

    private Collider2D EncontrarApoio(
        out Transform inimigo)
    {
        inimigo = null;

        Collider2D apoio = null;

        Bounds limitesElian =
            colisorElian.bounds;

        float limitePes =
            limitesElian.min.y +
            Mathf.Max(
                0.02f,
                limitesElian.size.y * faixaInferior
            );

        contatos.Clear();

        int quantidade =
            colisorElian.GetContacts(contatos);

        for (int i = 0; i < quantidade; i++)
        {
            ContactPoint2D contato = contatos[i];

            Collider2D outro =
                contato.collider == colisorElian
                    ? contato.otherCollider
                    : contato.collider;

            if (outro == null ||
                outro == colisorElian ||
                outro.isTrigger)
            {
                continue;
            }

            if (Mathf.Abs(contato.normal.y) <
                normalMinima)
            {
                continue;
            }

            if (contato.point.y > limitePes)
                continue;

            Transform candidato =
                EncontrarInimigo(outro.transform);

            if (candidato == null)
                continue;

            if (candidato == inimigoAtual)
            {
                inimigo = candidato;
                return outro;
            }

            if (apoio == null)
            {
                apoio = outro;
                inimigo = candidato;
            }
        }

        return apoio;
    }

    private Transform EncontrarInimigo(
        Transform objeto)
    {
        while (objeto != null)
        {
            if (objeto.CompareTag("Inimigo"))
                return objeto;

            objeto = objeto.parent;
        }

        return null;
    }

    private void ZerarContato()
    {
        inimigoAtual = null;
        tempoApoiado = 0f;
    }

    private void OnDisable()
    {
        ZerarContato();
    }
}