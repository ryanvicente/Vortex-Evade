\# 🎵 Vórtex Evade 



!\[Unity](https://img.shields.io/badge/Unity-100000?style=for-the-badge\&logo=unity\&logoColor=white)

!\[C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge\&logo=c-sharp\&logoColor=white)

!\[Gemini AI](https://img.shields.io/badge/Google%20Gemini-8E75B2?style=for-the-badge\&logo=googlebard\&logoColor=white)



Um jogo de sobrevivência estilo \*\*Bullet Hell\*\* onde as fases não são pré-programadas: elas são \*\*geradas em tempo real por Inteligência Artificial\*\* (Google Gemini) baseadas na análise rítmica da música escolhida pelo próprio jogador.



\---



\## 🎮 Sobre o Projeto



A proposta principal deste projeto é unir Processamento de Áudio, Inteligência Artificial Generativa e Game Design. O jogador pode carregar qualquer arquivo `.mp3`, `.wav` ou `.ogg` direto do seu computador. O jogo escuta a música, analisa os picos de energia e BPM, elabora um dossiê técnico e o envia para a API do Gemini. A IA, atuando como um "Diretor de Nível", coreografa os combos de ataque (lasers, labirintos, armadilhas) e devolve um arquivo JSON estruturado que o jogo transforma na fase final.



Tudo isso acontece em segundos, enquanto o jogador aguarda na tela de carregamento.



\---



\## ✨ Funcionalidades e Engenharia



\* \*\*🎙️ Analisador Dinâmico de Áudio:\*\* O código lê o espectro FFT da música frame a frame, criando uma média móvel de intensidade. Se a música for lenta, o sistema instrui a IA a criar ataques mais densos; se for rápida, aplica regras estritas de \*cooldown\* para manter o jogo justo.

\* \*\*🧠 Diretor de IA (Generative AI):\*\* Integração via API REST com a linha de modelos Gemini (Google AI Studio). A IA processa um catálogo pré-existente de 150 combos de ataques e os distribui ritmicamente pela timeline da música.

\* \*\*🛡️ Sistema de Redundância Absoluta (Fail-over):\*\* O jogo conta com um array em cascata de \*\*16 modelos diferentes do Gemini\*\* (do rápido `2.5-flash-lite` aos pesados `Pro`). Caso a cota gratuita estoure ou um servidor caia (Erros 429 ou 503), o script migra automaticamente para o próximo modelo em milissegundos, garantindo que o jogo nunca trave na tela de carregamento. Em último caso, aciona um "Plano B" offline.

\* \*\*📁 Integração Nativa de Arquivos (Windows):\*\* Ao invés de usar plugins de terceiros ou forçar o arquivo no editor, o jogo usa a `Comdlg32.dll` nativa do Windows via C# (`InteropServices`) para abrir a interface padrão do Explorer direto na Build final (`.exe`), permitindo importar músicas de forma limpa.

\* \*\*🕹️ Movimentação Fluida e VFX:\*\* Controle responsivo com mecânica de \*Dash\* baseada em \*IEnumerator\* (com invencibilidade e \*cooldown\*), sistema de inércia física (Rigidbody2D) e deformação visual dinâmica (Squash \& Stretch) baseada na velocidade atual.



\---



\## 🚀 Como Executar o Jogo



\### Pré-requisitos

\* Unity Editor (Testado na versão 2022+ / Unity 6)

\* Uma Chave de API gratuita do \*\*Google AI Studio\*\*.

