using UnityEngine;

public class ObstaculoAvancado : MonoBehaviour
{
    public enum TipoMovimento { 
        Reto, PerseguirJogador, Espiral, OndaSenoidal, Esticar, 
        Bumerangue, TremerAviso, ZigueZague, PulsarEscala, Inchar 
    }

    [System.Flags]
    public enum TipoEntrada { 
        Nenhum = 0,               
        FadeIn = 1 << 0,          
        EsticarHorizontal = 1 << 1, 
        EsticarVertical = 1 << 2,   
        CrescerDoCentro = 1 << 3,   
        GirarLoucamente = 1 << 4,   
        PiscarAviso = 1 << 5        
    }

    [Header("Design do Aviso")]
    public Color corDeAviso = new Color(1f, 0.8f, 0f, 0.6f); 

    private TipoMovimento movimento;
    private TipoEntrada animacaoEntrada;
    private float velocidade;
    private Vector2 direcaoBase;
    private float forcaExtra; 
    
    private Transform jogador;
    private Vector3 posicaoInicial;
    private Vector3 escalaInicial;
    private float tempoDecorrido;

    private SpriteRenderer meuSprite;
    private Color corInicial;
    private Vector3 escalaDeNascimento; 
    private bool finalizouEntrada = false;
    private float tempoDeVidaTotal; 
    
    private bool isAviso = false; 
    private float tamanhoMaximoDefinido = 0f; 

    public void ConfigurarInimigo(TipoMovimento tipoMov, Vector2 dir, float vel, float tempoVida, float forca, TipoEntrada tipoEnt, bool aviso = false, float tamanhoMax = 0f)
    {
        movimento = tipoMov;
        direcaoBase = dir;
        velocidade = vel;
        forcaExtra = forca;
        animacaoEntrada = tipoEnt;
        tempoDeVidaTotal = tempoVida; 
        isAviso = aviso; 
        
        tamanhoMaximoDefinido = tamanhoMax;

        Destroy(gameObject, tempoVida); 
    }

    void Start()
    {
        GameObject objJogador = GameObject.FindGameObjectWithTag("Player");
        if (objJogador != null) jogador = objJogador.transform;

        posicaoInicial = transform.position;
        escalaInicial = transform.localScale;

        meuSprite = GetComponent<SpriteRenderer>();
        if (meuSprite != null) 
        {
            corInicial = meuSprite.color;
            
            if (isAviso) 
            {
                corInicial = corDeAviso;
                Collider2D col = GetComponent<Collider2D>();
                if (col != null) col.enabled = false;
            }
        }

        if (animacaoEntrada != TipoEntrada.Nenhum)
        {
            escalaDeNascimento = escalaInicial;
            if (animacaoEntrada.HasFlag(TipoEntrada.EsticarHorizontal)) escalaDeNascimento.x = 0;
            if (animacaoEntrada.HasFlag(TipoEntrada.EsticarVertical)) escalaDeNascimento.y = 0;
            if (animacaoEntrada.HasFlag(TipoEntrada.CrescerDoCentro)) escalaDeNascimento = Vector3.zero;
            transform.localScale = escalaDeNascimento;

            if (animacaoEntrada.HasFlag(TipoEntrada.FadeIn) && meuSprite != null)
            {
                meuSprite.color = new Color(corInicial.r, corInicial.g, corInicial.b, 0f); 
            }
        }
        else
        {
            finalizouEntrada = true; 
        }
    }

    void Update()
    {
        tempoDecorrido += Time.deltaTime;

        if (!finalizouEntrada)
        {
            float duracaoDaAnimacao = isAviso ? tempoDeVidaTotal : 0.3f;
            float progressoAnimacao = tempoDecorrido / duracaoDaAnimacao;

            if (progressoAnimacao >= 1f)
            {
                progressoAnimacao = 1f;
                finalizouEntrada = true;
                transform.localScale = escalaInicial;
                if (meuSprite != null) 
                {
                    meuSprite.color = corInicial;
                    meuSprite.enabled = true; 
                }
            }

            if (animacaoEntrada.HasFlag(TipoEntrada.FadeIn) && meuSprite != null) 
                meuSprite.color = new Color(corInicial.r, corInicial.g, corInicial.b, corInicial.a * progressoAnimacao);

            if (animacaoEntrada.HasFlag(TipoEntrada.EsticarHorizontal) || animacaoEntrada.HasFlag(TipoEntrada.EsticarVertical) || animacaoEntrada.HasFlag(TipoEntrada.CrescerDoCentro))
                transform.localScale = Vector3.Lerp(escalaDeNascimento, escalaInicial, progressoAnimacao);

            if (animacaoEntrada.HasFlag(TipoEntrada.GirarLoucamente))
                transform.Rotate(0, 0, 1500 * Time.deltaTime);

            if (animacaoEntrada.HasFlag(TipoEntrada.PiscarAviso) && meuSprite != null && !finalizouEntrada)
                meuSprite.enabled = Mathf.PingPong(tempoDecorrido * 15f, 1f) > 0.5f;
        }

        switch (movimento)
        {
            case TipoMovimento.Reto:
                transform.Translate(direcaoBase * velocidade * Time.deltaTime, Space.World);
                break;
            
            case TipoMovimento.PerseguirJogador:
                if (jogador != null)
                {
                    if (Vector2.Distance(transform.position, jogador.position) > 2.5f)
                    {
                        Vector3 direcaoAlvo = (jogador.position - transform.position).normalized;
                        transform.position += direcaoAlvo * velocidade * Time.deltaTime;
                    }
                }
                break;

            case TipoMovimento.Espiral:
                if (jogador != null)
                {
                    if (Vector2.Distance(transform.position, jogador.position) > 2.5f)
                    {
                        Vector3 direcaoAlvo = (jogador.position - transform.position).normalized;
                        transform.position += direcaoAlvo * (velocidade * 0.5f) * Time.deltaTime;
                    }
                    transform.RotateAround(jogador.position, Vector3.forward, forcaExtra * Time.deltaTime);
                }
                break;

            case TipoMovimento.OndaSenoidal:
                Vector3 movimentoFrente = (Vector3)direcaoBase * velocidade * tempoDecorrido;
                Vector3 movimentoOnda = new Vector3(0, Mathf.Sin(tempoDecorrido * velocidade) * forcaExtra, 0);
                transform.position = posicaoInicial + movimentoFrente + movimentoOnda;
                break;

            case TipoMovimento.Esticar:
                transform.localScale += new Vector3(velocidade * Time.deltaTime, 0, 0);
                break;


            case TipoMovimento.Inchar:
                // Faz crescer uniformemente
                transform.localScale += new Vector3(velocidade * Time.deltaTime, velocidade * Time.deltaTime, 0);
                
                // Aplica a GAIOLA DE TAMANHO se ela foi definida!
                if(tamanhoMaximoDefinido > 0f)
                {
                    // Clampa a escala em relação à escala inicial encolhida
                    float clampedX = Mathf.Clamp(transform.localScale.x, 0f, escalaInicial.x * tamanhoMaximoDefinido);
                    float clampedY = Mathf.Clamp(transform.localScale.y, 0f, escalaInicial.y * tamanhoMaximoDefinido);
                    transform.localScale = new Vector3(clampedX, clampedY, 1f);
                }
                break;

            case TipoMovimento.Bumerangue:
                float vaiEVolta = Mathf.Sin(tempoDecorrido * velocidade) * forcaExtra;
                transform.position = posicaoInicial + (Vector3)direcaoBase * vaiEVolta;
                break;

            case TipoMovimento.TremerAviso:
                float tremorX = Random.Range(-forcaExtra, forcaExtra);
                float tremorY = Random.Range(-forcaExtra, forcaExtra);
                transform.position = posicaoInicial + new Vector3(tremorX, tremorY, 0);
                break;

            case TipoMovimento.ZigueZague:
                Vector3 avanco = (Vector3)direcaoBase * velocidade * tempoDecorrido;
                Vector2 perpendicular = new Vector2(-direcaoBase.y, direcaoBase.x); 
                float quique = Mathf.PingPong(tempoDecorrido * velocidade * 2f, forcaExtra) - (forcaExtra / 2f);
                transform.position = posicaoInicial + avanco + (Vector3)(perpendicular * quique);
                break;

            case TipoMovimento.PulsarEscala:
                transform.Translate(direcaoBase * velocidade * Time.deltaTime, Space.World);
                if (finalizouEntrada) 
                {
                    float pulso = 1f + Mathf.Sin(tempoDecorrido * forcaExtra) * 0.5f; 
                    transform.localScale = escalaInicial * pulso;
                }
                break;
        }
    }
}