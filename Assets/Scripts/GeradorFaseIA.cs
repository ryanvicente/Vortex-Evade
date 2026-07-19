using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System.Collections.Generic;

public class GeradorFaseIA : MonoBehaviour
{
    [Header("Telas de Falha")]
    [Tooltip("Arraste o seu novo painel de erro aqui")]
    public GameObject painelDeErro; 
    [Tooltip("Arraste o painel de loading para podermos desligá-lo")]
    public GameObject painelDeCarregamento;
    [Header("Configuração da IA")]
    [Tooltip("Cole aqui a API Key gerada no Google AI Studio")]
    public string apiKeyDaIA = ""; // Cole a chave no Inspector

    // --- SISTEMA DE REDUNDÂNCIA DE MODELOS---
    // Ordem de prioridade: Dos mais rápidos/leves para os mais pesados.
private string[] modelosGemini = new string[]
    {
        // A Linha de Frente (Modelos ultrarrápidos e com limites gigantes)
        "gemini-2.5-flash-lite",
        "gemini-2.5-flash",
        "gemini-2.0-flash-lite",
        "gemini-2.0-flash",
        
        // Os Apontadores Automáticos (O Google sempre aponta estes para o servidor mais vazio)
        "gemini-flash-lite-latest",
        "gemini-flash-latest",
        
        // A Nova Geração / Previews (Rápidos e servem como ótimo backup)
        "gemini-3.5-flash",
        "gemini-3.1-flash-lite",
        "gemini-3.1-flash-lite-preview",
        "gemini-3-flash-preview",

        // Versões Específicas Fixas (Se tudo mudar, esses nomes nunca mudam)
        "gemini-2.0-flash-001",
        "gemini-2.0-flash-lite-001",

        // A Artilharia Pesada (Modelos "Pro" - São perfeitos, mas o limite grátis esgota rápido)
        "gemini-pro-latest",
        "gemini-2.5-pro",
        "gemini-3.1-pro-preview",
        "gemini-3-pro-preview"
    };
    [Header("Catálogo de Combos")]
    [TextArea(5, 10)]
    public string instrucoesDaFase = "Os combos abaixo serão enviados para a IA construir a fase.";

    // O catálogo com os 150 combos
    private string catalogoDeCombinaacoes = @"
// ==========================================
//ENCURRALAR E PUNIR (Prende, depois atira)
// ==========================================
// 1
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 2
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 1.5, ""idAtaque"": 5 },
// 3
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 4
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 1.5, ""idAtaque"": 35 },
// 5
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 1.5, ""idAtaque"": 47 },
// 6
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 1.5, ""idAtaque"": 1 },
// 7
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 1.5, ""idAtaque"": 22 },
// 8
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 1.5, ""idAtaque"": 45 },
// 9
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 1.5, ""idAtaque"": 10 },
// 11
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 12
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.5, ""idAtaque"": 35 },
// 13
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.5, ""idAtaque"": 47 },
// 14
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 15
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.5, ""idAtaque"": 5 },

// ==========================================
//DIVISÃO DE TELA (Bloqueia lado, depois atira)
// ==========================================
// 16
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 13 },
// 17
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 33 },
// 18
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 12 },
// 19
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 32 },
// 20
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 1 },
// 21
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 1 },
// 22
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 18 },
// 23
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 18 },
// 24
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 8 },
// 25
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 8 },
// 26
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 45 },
// 27
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 48 },
// 28
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 40 },
// 29
{ ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 41 },
// 30
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 1.0, ""idAtaque"": 22 },

// ==========================================
//GRADE E XADREZ (Forma labirinto, depois ataca)
// ==========================================
// 31
{ ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 32
{ ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 16 },
// 33
{ ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 35 },
// 34
{ ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 47 },
// 35
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 36
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 37
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 5 },
// 38
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 11 },
// 39
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 16 },
// 40
{ ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 30 },
// 41
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 7 },
// 42
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 21 },
// 43
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 2 },
// 44
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 10 },
// 45
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 33 },

// ==========================================
// TESTE DE DASH (Dois ataques simultâneos cruzados)
// ==========================================
// 46
{ ""tempo"": 0.0, ""idAtaque"": 23 }, { ""tempo"": 0.0, ""idAtaque"": 19 },
// 47
{ ""tempo"": 0.0, ""idAtaque"": 23 }, { ""tempo"": 0.0, ""idAtaque"": 25 },
// 48
{ ""tempo"": 0.0, ""idAtaque"": 23 }, { ""tempo"": 0.0, ""idAtaque"": 26 },
// 49
{ ""tempo"": 0.0, ""idAtaque"": 40 }, { ""tempo"": 0.0, ""idAtaque"": 6 },
// 50
{ ""tempo"": 0.0, ""idAtaque"": 41 }, { ""tempo"": 0.0, ""idAtaque"": 39 },
// 51
{ ""tempo"": 0.0, ""idAtaque"": 28 }, { ""tempo"": 0.0, ""idAtaque"": 10 },
// 52
{ ""tempo"": 0.0, ""idAtaque"": 29 }, { ""tempo"": 0.0, ""idAtaque"": 2 },
// 53
{ ""tempo"": 0.0, ""idAtaque"": 5 }, { ""tempo"": 0.0, ""idAtaque"": 2 },
// 54
{ ""tempo"": 0.0, ""idAtaque"": 5 }, { ""tempo"": 0.0, ""idAtaque"": 10 },
// 55
{ ""tempo"": 0.0, ""idAtaque"": 37 }, { ""tempo"": 0.0, ""idAtaque"": 20 },
// 56
{ ""tempo"": 0.0, ""idAtaque"": 19 }, { ""tempo"": 0.0, ""idAtaque"": 1 },
// 57
{ ""tempo"": 0.0, ""idAtaque"": 19 }, { ""tempo"": 0.0, ""idAtaque"": 22 },
// 58
{ ""tempo"": 0.0, ""idAtaque"": 19 }, { ""tempo"": 0.0, ""idAtaque"": 45 },
// 59
{ ""tempo"": 0.0, ""idAtaque"": 44 }, { ""tempo"": 0.5, ""idAtaque"": 3 },
// 60
{ ""tempo"": 0.0, ""idAtaque"": 44 }, { ""tempo"": 0.5, ""idAtaque"": 5 },

// ==========================================
// INÉRCIA E ENGANO (Distração e tiro rápido)
// ==========================================
// 61
{ ""tempo"": 0.0, ""idAtaque"": 8 }, { ""tempo"": 1.0, ""idAtaque"": 12 },
// 62
{ ""tempo"": 0.0, ""idAtaque"": 8 }, { ""tempo"": 1.0, ""idAtaque"": 13 },
// 63
{ ""tempo"": 0.0, ""idAtaque"": 31 }, { ""tempo"": 1.0, ""idAtaque"": 20 },
// 64
{ ""tempo"": 0.0, ""idAtaque"": 31 }, { ""tempo"": 1.0, ""idAtaque"": 3 },
// 65
{ ""tempo"": 0.0, ""idAtaque"": 31 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 66
{ ""tempo"": 0.0, ""idAtaque"": 4 }, { ""tempo"": 1.0, ""idAtaque"": 10 },
// 67
{ ""tempo"": 0.0, ""idAtaque"": 14 }, { ""tempo"": 1.0, ""idAtaque"": 2 },
// 68
{ ""tempo"": 0.0, ""idAtaque"": 38 }, { ""tempo"": 1.0, ""idAtaque"": 20 },
// 69
{ ""tempo"": 0.0, ""idAtaque"": 38 }, { ""tempo"": 1.0, ""idAtaque"": 3 },
// 70
{ ""tempo"": 0.0, ""idAtaque"": 38 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 71
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 1.0, ""idAtaque"": 3 },
// 72
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 73
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 1.0, ""idAtaque"": 20 },
// 74
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 1.0, ""idAtaque"": 35 },
// 75
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 1.0, ""idAtaque"": 47 },

// ==========================================
// O SANDUÍCHE (Ataques que fecham juntos)
// ==========================================
// 76
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 10 },
// 77
{ ""tempo"": 0.0, ""idAtaque"": 10 }, { ""tempo"": 0.0, ""idAtaque"": 2 },
// 78
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 23 },
// 79
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 80
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 41 },
// 81
{ ""tempo"": 0.0, ""idAtaque"": 10 }, { ""tempo"": 0.0, ""idAtaque"": 28 },
// 82
{ ""tempo"": 0.0, ""idAtaque"": 10 }, { ""tempo"": 0.0, ""idAtaque"": 29 },
// 83
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 28 },
// 84
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 29 },
// 85
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 86
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 41 },
// 87
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 23 },
// 88
{ ""tempo"": 0.0, ""idAtaque"": 25 }, { ""tempo"": 0.0, ""idAtaque"": 12 },
// 89
{ ""tempo"": 0.0, ""idAtaque"": 25 }, { ""tempo"": 0.0, ""idAtaque"": 13 },
// 90
{ ""tempo"": 0.0, ""idAtaque"": 26 }, { ""tempo"": 0.0, ""idAtaque"": 18 },

// ==========================================
// INFERNO BALÍSTICO (Combos Triplos Dinâmicos)
// ==========================================
// 91
{ ""tempo"": 0.0, ""idAtaque"": 12 }, { ""tempo"": 0.0, ""idAtaque"": 13 }, { ""tempo"": 0.5, ""idAtaque"": 1 },
// 92
{ ""tempo"": 0.0, ""idAtaque"": 32 }, { ""tempo"": 0.0, ""idAtaque"": 33 }, { ""tempo"": 0.5, ""idAtaque"": 22 },
// 93
{ ""tempo"": 0.0, ""idAtaque"": 4 }, { ""tempo"": 0.0, ""idAtaque"": 14 }, { ""tempo"": 1.0, ""idAtaque"": 3 },
// 94
{ ""tempo"": 0.0, ""idAtaque"": 4 }, { ""tempo"": 0.0, ""idAtaque"": 14 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 95
{ ""tempo"": 0.0, ""idAtaque"": 4 }, { ""tempo"": 0.0, ""idAtaque"": 14 }, { ""tempo"": 1.0, ""idAtaque"": 35 },
// 96
{ ""tempo"": 0.0, ""idAtaque"": 8 }, { ""tempo"": 0.0, ""idAtaque"": 1 }, { ""tempo"": 1.0, ""idAtaque"": 20 },
// 97
{ ""tempo"": 0.0, ""idAtaque"": 31 }, { ""tempo"": 0.0, ""idAtaque"": 22 }, { ""tempo"": 1.0, ""idAtaque"": 3 },
// 98
{ ""tempo"": 0.0, ""idAtaque"": 16 }, { ""tempo"": 0.0, ""idAtaque"": 1 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 99
{ ""tempo"": 0.0, ""idAtaque"": 30 }, { ""tempo"": 0.0, ""idAtaque"": 22 }, { ""tempo"": 1.0, ""idAtaque"": 35 },
// 100
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 0.0, ""idAtaque"": 1 }, { ""tempo"": 1.0, ""idAtaque"": 47 },

// ==========================================
// CURRAL DA MORTE (Combos Triplos de Espaço)
// ==========================================
// 101
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 102
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 103
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.5, ""idAtaque"": 35 },
// 104
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 20 },
// 105
{ ""tempo"": 0.0, ""idAtaque"": 17 }, { ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 106
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 0.0, ""idAtaque"": 7 }, { ""tempo"": 1.5, ""idAtaque"": 35 },
// 107
{ ""tempo"": 0.0, ""idAtaque"": 9 }, { ""tempo"": 0.0, ""idAtaque"": 21 }, { ""tempo"": 1.5, ""idAtaque"": 47 },
// 108
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 10 }, { ""tempo"": 1.0, ""idAtaque"": 20 },
// 109
{ ""tempo"": 0.0, ""idAtaque"": 2 }, { ""tempo"": 0.0, ""idAtaque"": 10 }, { ""tempo"": 1.0, ""idAtaque"": 5 },
// 110
{ ""tempo"": 0.0, ""idAtaque"": 42 }, { ""tempo"": 0.0, ""idAtaque"": 43 }, { ""tempo"": 1.0, ""idAtaque"": 1 },

// ==========================================
// LASERS CORTANTES (Cruzamento Simultâneo)
// ==========================================
// 111
{ ""tempo"": 0.0, ""idAtaque"": 28 }, { ""tempo"": 0.0, ""idAtaque"": 29 },
// 112
{ ""tempo"": 0.0, ""idAtaque"": 40 }, { ""tempo"": 0.0, ""idAtaque"": 41 },
// 113
{ ""tempo"": 0.0, ""idAtaque"": 3 }, { ""tempo"": 0.0, ""idAtaque"": 29 },
// 114
{ ""tempo"": 0.0, ""idAtaque"": 5 }, { ""tempo"": 0.0, ""idAtaque"": 28 },
// 115
{ ""tempo"": 0.0, ""idAtaque"": 37 }, { ""tempo"": 0.0, ""idAtaque"": 28 },
// 116
{ ""tempo"": 0.0, ""idAtaque"": 37 }, { ""tempo"": 0.0, ""idAtaque"": 29 },
// 117
{ ""tempo"": 0.0, ""idAtaque"": 37 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 118
{ ""tempo"": 0.0, ""idAtaque"": 37 }, { ""tempo"": 0.0, ""idAtaque"": 41 },
// 119
{ ""tempo"": 0.0, ""idAtaque"": 5 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 120
{ ""tempo"": 0.0, ""idAtaque"": 5 }, { ""tempo"": 0.0, ""idAtaque"": 41 },

// ==========================================
// GIGANTES + MINI TIROS (Massivo + Rápido)
// ==========================================
// 121
{ ""tempo"": 0.0, ""idAtaque"": 15 }, { ""tempo"": 0.5, ""idAtaque"": 12 },
// 122
{ ""tempo"": 0.0, ""idAtaque"": 16 }, { ""tempo"": 0.5, ""idAtaque"": 13 },
// 123
{ ""tempo"": 0.0, ""idAtaque"": 11 }, { ""tempo"": 0.5, ""idAtaque"": 1 },
// 124
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 22 },
// 125
{ ""tempo"": 0.0, ""idAtaque"": 44 }, { ""tempo"": 0.5, ""idAtaque"": 45 },
// 126
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 12 },
// 127
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 13 },
// 128
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 1 },
// 129
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 22 },
// 130
{ ""tempo"": 0.0, ""idAtaque"": 20 }, { ""tempo"": 0.5, ""idAtaque"": 45 },
// 131
{ ""tempo"": 0.0, ""idAtaque"": 11 }, { ""tempo"": 0.0, ""idAtaque"": 23 },
// 132
{ ""tempo"": 0.0, ""idAtaque"": 16 }, { ""tempo"": 0.0, ""idAtaque"": 23 },
// 133
{ ""tempo"": 0.0, ""idAtaque"": 30 }, { ""tempo"": 0.0, ""idAtaque"": 23 },
// 134
{ ""tempo"": 0.0, ""idAtaque"": 11 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 135
{ ""tempo"": 0.0, ""idAtaque"": 16 }, { ""tempo"": 0.0, ""idAtaque"": 41 },
// 136
{ ""tempo"": 0.0, ""idAtaque"": 30 }, { ""tempo"": 0.0, ""idAtaque"": 40 },
// 137
{ ""tempo"": 0.0, ""idAtaque"": 45 }, { ""tempo"": 0.5, ""idAtaque"": 19 },
// 138
{ ""tempo"": 0.0, ""idAtaque"": 45 }, { ""tempo"": 0.5, ""idAtaque"": 25 },
// 139
{ ""tempo"": 0.0, ""idAtaque"": 45 }, { ""tempo"": 0.5, ""idAtaque"": 26 },
// 140
{ ""tempo"": 0.0, ""idAtaque"": 49 }, { ""tempo"": 0.0, ""idAtaque"": 24 },
// 141
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 3 },
// 142
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 5 },
// 143
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 28 },
// 144
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 29 },
// 145
{ ""tempo"": 0.0, ""idAtaque"": 48 }, { ""tempo"": 1.5, ""idAtaque"": 37 },
// 146
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.0, ""idAtaque"": 12 },
// 147
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.0, ""idAtaque"": 13 },
// 148
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.0, ""idAtaque"": 1 },
// 149
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.0, ""idAtaque"": 22 },
// 150
{ ""tempo"": 0.0, ""idAtaque"": 46 }, { ""tempo"": 1.0, ""idAtaque"": 45 }
";

    // ==========================================
    // ESTRUTURAS DE DADOS (JSON)
    // ==========================================
    [System.Serializable] public class RequestWrapper { public Content[] contents; }
    [System.Serializable] public class Content { public Part[] parts; }
    [System.Serializable] public class Part { public string text; }

    [System.Serializable] public class GeminiResponse { public Candidate[] candidates; }
    [System.Serializable] public class Candidate { public ResponseContent content; }
    [System.Serializable] public class ResponseContent { public Part[] parts; }

    [System.Serializable]
    public class RespostaFase 
    {
        public Ataque[] ataques;
    }

    [System.Serializable]
    public class Ataque 
    {
        public float tempo;
        public int idAtaque; 
    }

    // ==========================================
    // FLUXO DE COMUNICAÇÃO
    // ==========================================
    public void PedirFaseParaIA(string dadosDaMusica)
    {
        if (string.IsNullOrEmpty(apiKeyDaIA)) return;
        StartCoroutine(EnviarRequisicaoParaIA(dadosDaMusica));
    }

    private IEnumerator EnviarRequisicaoParaIA(string dadosDaMusica)
    {
        if (string.IsNullOrEmpty(apiKeyDaIA)) yield break;

        // Prompt detalhado com as regras matemáticas para a IA
string promptComando = @"Você é o diretor de level design de um jogo bullet hell.
Sua missão é criar uma fase justa, divertida e rítmica, conectando alguns combos predefinidos com as batidas da música.

Batidas (Beats) da música detectados em segundos: " + dadosDaMusica + @"

CATÁLOGO COM 150 COMBOS DISPONÍVEIS:
" + catalogoDeCombinaacoes + @"

REGRAS MATEMÁTICAS E DE JUSTIÇA (MUITO IMPORTANTES):
1. INÍCIO: No catálogo, o 'tempo' 0.0 representa o início do combo.
2. SOMA: Escolha uma batida e SOME o valor dela aos ataques do combo. Ex: Combo 1 na batida de 4.5s vira: {""tempo"": 4.5, ""idAtaque"": 9}, {""tempo"": 6.0, ""idAtaque"": 3}.
3. COOLDOWN (JUSTIÇA): NUNCA sobreponha combos! Se você colocar um combo na batida de 10.0s, IGNORE as batidas logo em seguida. Deixe um intervalo VAZIO de pelo menos 1 a 2 segundos de 'respiro' entre o fim de um combo e o início do próximo.
4. QUANTIDADE: NÃO use todas as batidas fornecidas! Ignore 45% das batidas. Escolha apenas pontos espaçados e estratégicos para criar um fluxo de jogo divertido, não um caos de tela cheia.
5. PROGRESSÃO: Use combos curtos (2 ataques) no início e combos maiores apenas nos minutos finais.
6. FORMATO: Responda APENAS com um objeto JSON válido, contendo a lista 'ataques', sem nenhuma marcação markdown ou aspas triplas.
Formato exato esperado: {""ataques"":[{""tempo"":1.2, ""idAtaque"":9},{""tempo"":2.7, ""idAtaque"":3}]}";

        RequestWrapper pacoteEnvio = new RequestWrapper();
        pacoteEnvio.contents = new Content[] { new Content { parts = new Part[] { new Part { text = promptComando } } } };

        string jsonCorpo = JsonUtility.ToJson(pacoteEnvio);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonCorpo);

        bool sucessoGlobal = false;

        // O loop varre os modelos cadastrados de cima para baixo
        for (int i = 0; i < modelosGemini.Length; i++)
        {
            string modeloAtual = modelosGemini[i];
            Debug.Log($"[GeradorIA] Tentando coreografar fase com o modelo: <color=cyan>{modeloAtual}</color>...");

            // Constrói a URL dinamicamente injetando o modelo da vez
            string urlFinal = $"https://generativelanguage.googleapis.com/v1beta/models/{modeloAtual}:generateContent?key={apiKeyDaIA}";

            using (UnityWebRequest request = new UnityWebRequest(urlFinal, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    // DEU CERTO! Processa os dados e interrompe o loop de tentativas
                    sucessoGlobal = true;
                    Debug.Log($"<color=green><b>Sucesso! Fase gerada usando o modelo {modeloAtual}.</b></color>");
                    Debug.Log($"<color=yellow>RESPOSTA BRUTA DA IA:</color>\n{request.downloadHandler.text}");
                    ProcessarRespostaDaIA(request.downloadHandler.text);
                    break; 
                }
                else
                {
                    // FALHOU (Pode ser erro 503 de modelo ocupado ou 429 de limite estourado)
                    Debug.LogWarning($"[GeradorIA] O modelo {modeloAtual} falhou (Código: {request.responseCode}). Pulando para o próximo da lista...");
                    
                    // Espera 1 segundo para o servidor respirar antes do próximo modelo
                    yield return new WaitForSeconds(1f);
                }
            }
        }

        // SE TODOS OS MODELOS FALHAREM
        if (!sucessoGlobal)
        {
            Debug.LogError("<color=red><b>Falha Crítica: Todos os modelos do Gemini falharam ou você está sem internet!</b></color>");
            MostrarTelaDeErro();
        }
    }

    private void ProcessarRespostaDaIA(string jsonBrutoDoGoogle)
    {
        try
        {
            // Extrai o texto da resposta do Gemini
            GeminiResponse respostaGoogle = JsonUtility.FromJson<GeminiResponse>(jsonBrutoDoGoogle);
            string textoInternoIA = respostaGoogle.candidates[0].content.parts[0].text;

            // Limpa as crases e a palavra json que o Gemini costuma colocar
            textoInternoIA = textoInternoIA.Replace("```json", "").Replace("```", "").Trim();
            RespostaFase fasePronta = JsonUtility.FromJson<RespostaFase>(textoInternoIA);

            // FILTRO DE LIMPEZA E BALANCEAMENTO

            if (fasePronta != null && fasePronta.ataques != null)
            {
                // Coloca tudo em ordem de tempo (do menor para o maior)
                List<GeradorFaseIA.Ataque> listaOrdenada = new List<GeradorFaseIA.Ataque>(fasePronta.ataques);
                listaOrdenada.Sort((a, b) => a.tempo.CompareTo(b.tempo));

                List<GeradorFaseIA.Ataque> listaLimpa = new List<GeradorFaseIA.Ataque>();
                float ultimoTempoAceito = -99f;
                
                // Tempo mínimo de sobrevivência entre um ataque e outro
                float tempoMinimoEntreAtaques = 1.2f; 

                foreach (var ataqueAtual in listaOrdenada)
                {
                    // Se o ataque atual tem uma distância segura do último que passou pelo filtro
                    if (ataqueAtual.tempo >= ultimoTempoAceito + tempoMinimoEntreAtaques)
                    {
                        listaLimpa.Add(ataqueAtual);
                        ultimoTempoAceito = ataqueAtual.tempo;
                    }
                }

                Debug.Log($"<color=yellow>Filtro Ativado:</color> A IA mandou {fasePronta.ataques.Length} ataques caóticos. Nós filtramos para {listaLimpa.Count} ataques jogáveis.");

                // Substitui a lista de ataques original bagunçada pela lista limpa
                fasePronta.ataques = listaLimpa.ToArray();
            }
            // ==========================================

            Debug.Log("<color=green><b>Combos Coreografados com Sucesso! Enviando ao Diretor...</b></color>");

            DiretorAutomatico diretorAuto = FindAnyObjectByType<DiretorAutomatico>();
            if (diretorAuto != null)
            {
                // Agora o Diretor recebe o array já filtrado e ordenado
                diretorAuto.DefinirEExecutarFase(fasePronta.ataques);
                return;
            }

            DiretorDeDesafios diretorDesafios = FindAnyObjectByType<DiretorDeDesafios>();
            if (diretorDesafios != null)
            {
                // Se o seu DiretorDeDesafios precisar rodar a fase diretamente
                // diretorDesafios.DefinirEExecutarFase(fasePronta.ataques);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Erro ao processar JSON da IA. Tentando carregar Plano B de emergência: " + e.Message);
            MostrarTelaDeErro();
        }
    }

    // Essa função desliga o minigame e mostra a tela de Erro
    private void MostrarTelaDeErro()
    {
        Debug.LogError("Falha crítica ao carregar IA. Mostrando tela de erro ao jogador.");
        
        // Esconde a tela de carregamento (e o minigame junto)
        if (painelDeCarregamento != null) 
        {
            painelDeCarregamento.SetActive(false);
        }

        // Mostra a tela de erro com o botão de voltar
        if (painelDeErro != null) 
        {
            painelDeErro.SetActive(true);
        }

        // Garante que o tempo está a correr normal para o jogador poder clicar
        Time.timeScale = 1f; 
    }

    // Essa função será chamada pelo botão da sua nova tela
    public void BotaoVoltarParaMenuDeFases()
    {
        Time.timeScale = 1f;
        // Substitua pelo nome exato da cena de menu/seleção
        UnityEngine.SceneManagement.SceneManager.LoadScene("SelecaoFases"); 
    }
}