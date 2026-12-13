using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Indicador visual: apenas le o estado da bencao, sem alterar a jogabilidade.
[DisallowMultipleComponent]
public class ElianHUDAscensao : MonoBehaviour
{
    private ElianBencaos bencaos;
    private TextMeshProUGUI referencia;
    private RectTransform painel;
    private TextMeshProUGUI estado;
    private TextMeshProUGUI aviso;
    private Image[] partesIcone;

    private Vector2 deslocamento;
    private float escala;
    private float duracaoAviso;
    private float ocultarAvisoEm;
    private bool estadoAnterior;
    private bool possuiaAnteriormente;

    private static readonly Color CorAtiva = new Color32(231, 193, 110, 255);
    private static readonly Color CorInativa = new Color32(166, 166, 166, 255);

    public void Inicializar(ElianBencaos origem, TextMeshProUGUI textoHUD,
        Vector2 posicao, float tamanho, float duracao)
    {
        bencaos = origem;
        referencia = textoHUD;
        deslocamento = posicao;
        escala = Mathf.Max(0.1f, tamanho);
        duracaoAviso = Mathf.Max(0f, duracao);
    }

    private void LateUpdate()
    {
        if (bencaos == null || referencia == null)
        {
            OcultarPainel();
            possuiaAnteriormente = false;
            return;
        }

        if (!bencaos.PossuiAscensao)
        {
            OcultarPainel();
            possuiaAnteriormente = false;
            return;
        }

        if (painel == null)
        {
            CriarPainel();
            possuiaAnteriormente = false;
        }

        painel.gameObject.SetActive(true);

        bool ativa = bencaos.AscensaoAtiva;
        if (!possuiaAnteriormente || ativa != estadoAnterior)
        {
            AtualizarEstado(ativa);

            if (possuiaAnteriormente && duracaoAviso > 0f)
            {
                aviso.text = ativa ? "Ascensão ativada" : "Ascensão desativada";
                aviso.color = ativa ? CorAtiva : CorInativa;
                aviso.gameObject.SetActive(true);
                ocultarAvisoEm = Time.unscaledTime + duracaoAviso;
            }

            estadoAnterior = ativa;
            possuiaAnteriormente = true;
        }

        if (aviso.gameObject.activeSelf && Time.unscaledTime >= ocultarAvisoEm)
            aviso.gameObject.SetActive(false);
    }

    private void CriarPainel()
    {
        painel = CriarRect("HUD_Ascensao", referencia.rectTransform,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            deslocamento, new Vector2(190f, 40f));
        painel.localScale = Vector3.one * escala;

        RectTransform icone = CriarRect("Icone_Ascensao", painel,
            new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(18f, 0f), new Vector2(36f, 36f));

        // Uma seta, construida com imagens de UI, sem fontes de simbolos
        // ou texturas externas. A cor das partes indica o estado real.
        partesIcone = new Image[]
        {
            CriarTraco(icone, "Haste", new Vector2(0f, -5f), new Vector2(4f, 20f), 0f),
            CriarTraco(icone, "PontaEsquerda", new Vector2(-5f, 6f), new Vector2(15f, 4f), 45f),
            CriarTraco(icone, "PontaDireita", new Vector2(5f, 6f), new Vector2(15f, 4f), -45f)
        };

        estado = CriarTexto("Estado", painel, new Vector2(0f, 0.5f),
            new Vector2(0f, 0.5f), new Vector2(41f, 0f),
            new Vector2(149f, 40f), 25f);
        aviso = CriarTexto("Aviso", painel, new Vector2(0f, 0f),
            new Vector2(0f, 1f), new Vector2(0f, -3f),
            new Vector2(300f, 36f), 24f);
        aviso.gameObject.SetActive(false);
    }

    private void AtualizarEstado(bool ativa)
    {
        Color cor = ativa ? CorAtiva : CorInativa;
        foreach (Image parte in partesIcone)
            parte.color = cor;

        estado.text = ativa ? "ATIVA" : "INATIVA";
        estado.color = cor;
    }

    private static RectTransform CriarRect(string nome, RectTransform pai,
        Vector2 ancora, Vector2 pivo, Vector2 posicao, Vector2 tamanho)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform));
        objeto.layer = pai.gameObject.layer;
        RectTransform rect = (RectTransform)objeto.transform;
        rect.SetParent(pai, false);
        rect.anchorMin = ancora;
        rect.anchorMax = ancora;
        rect.pivot = pivo;
        rect.sizeDelta = tamanho;
        rect.anchoredPosition = posicao;
        return rect;
    }

    private static Image CriarTraco(RectTransform pai, string nome,
        Vector2 posicao, Vector2 tamanho, float rotacao)
    {
        RectTransform rect = CriarRect(nome, pai,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), posicao, tamanho);
        rect.localRotation = Quaternion.Euler(0f, 0f, rotacao);
        Image imagem = rect.gameObject.AddComponent<Image>();
        imagem.raycastTarget = false;
        return imagem;
    }

    private TextMeshProUGUI CriarTexto(string nome, RectTransform pai,
        Vector2 ancora, Vector2 pivo, Vector2 posicao, Vector2 tamanho, float fonte)
    {
        RectTransform rect = CriarRect(nome, pai, ancora, pivo, posicao, tamanho);
        TextMeshProUGUI texto = rect.gameObject.AddComponent<TextMeshProUGUI>();
        texto.font = referencia.font;
        if (referencia.fontSharedMaterial != null)
            texto.fontSharedMaterial = referencia.fontSharedMaterial;
        texto.fontSize = fonte;
        texto.alignment = TextAlignmentOptions.Left;
        texto.enableWordWrapping = false;
        texto.raycastTarget = false;
        return texto;
    }

    private void OcultarPainel()
    {
        if (painel != null)
            painel.gameObject.SetActive(false);
        if (aviso != null)
            aviso.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        OcultarPainel();
        possuiaAnteriormente = false;
    }

    private void OnDestroy()
    {
        if (painel != null)
            Destroy(painel.gameObject);
    }
}
