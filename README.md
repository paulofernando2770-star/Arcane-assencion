# Arcane Ascension 0.4.0 · Grimório Vivo

**[Baixar para o Bunny Loader (.bl)](https://github.com/paulofernando2770-star/Arcane-assencion/raw/22c93a1a9d6ec840258c941d14bb845f04abf1ef/entregas/ArcaneAscension-0.4.0.bl)** · [Mesmo arquivo em ZIP](https://github.com/paulofernando2770-star/Arcane-assencion/raw/22c93a1a9d6ec840258c941d14bb845f04abf1ef/entregas/ArcaneAscension-0.4.0.zip) · [Testes e limitações](docs/validacao.md)

Versão para teste no Android. Os testes usaram código oficial do Bunny Loader e uma simulação das partes nativas do jogo. Ainda falta executar o pacote em um aparelho com a DLL da instalação de destino.

## Como começar

1. Faça backup do personagem, do mundo e dos dados de mods pelo Bunny Loader. Guarde o pacote anterior. Esta atualização mantém o mesmo identificador e substitui a instalação anterior.
2. Baixe só um dos arquivos acima, sem extrair. Abra **Pacotes → Importar pacote**, escolha o arquivo, ative **Arcane Ascension** e reinicie o jogo. Para o primeiro teste, use uma cópia do mundo só com o Arcane ativo.
3. Na bancada, use **5 madeiras para o Atlas Arcano** e **12 madeiras e 2 estrelas caídas para o Broto Celeste**. Se você já tem o livro da versão anterior, pode usar o mesmo.
4. Selecione o livro na barra rápida e toque no botão de usar o item. Abra em um lugar seguro. O mundo continua em movimento. Toque em **Fechar** para voltar.
5. Comece por **Provas → Bosque**. Acerte inimigos com o Broto e experimente pular para acertar no ar. Assim você avança também na prova de Maré. Use **Forja → Receitas dos Teares** para conferir o que falta para criar seu primeiro Tear.

![Prévia dos feitiços em movimento](docs/feiticos.gif)

A animação reproduz comandos de desenho do mod em uma cena de teste com tempo desacelerado e colisões simuladas. A imagem do livro usa o layout da interface com fonte e painéis aproximados. Ambas as prévias ficam fora do pacote.

## Oito formas de atacar

| Cajado | Como tirar proveito |
|---|---|
| Broto Celeste | Dê espaço ao broto. Duas folhas se abrem depois de 12 ticks para pegar os inimigos dos lados. |
| Ferrão Real | Faça os inimigos cruzarem a videira enquanto ela cresce e recolhe. Ela fica presa ao ponto de lançamento. |
| Lua Cativa | Lance, depois mude de posição. O caminho de volta acompanha o personagem e pode atingir um alvo novamente. |
| Maré Astral | Mire entre inimigos em alturas diferentes. A frente de água se alarga até 90 pixels. |
| Meridiano | Um fio mostra a linha de tiro. O raio acende no oitavo tick, atinge até cinco alvos e para na parede. |
| Sol de Vidro | Faça a carga cair em arco sobre o grupo. O contato ou o fim do voo cria uma explosão com raio de até 68 pixels. |
| Coroa do Vazio | Plante um vórtice na rota do inimigo. Ele procura um alvo próximo, ancora e ataca em três pulsos. |
| Oitava | Mire numa parede. No primeiro ricochete, o disparo central abre dois raios laterais. Os dois não se multiplicam de novo. |

As 75 armas originais contempladas mantêm seus ataques nativos. Projéteis mágicos diretos identificados recebem efeitos de uma das seis escolas e podem avançar nas provas e ativar ecos. O efeito visual pode ser desligado separadamente das regras de jogo.

## Dentro do Atlas

![Prévia da Forja, com contagem da mochila](docs/atlas.png)

**Jornada** abre no capítulo detectado pelos chefes derrotados. Há 12 capítulos com rotas, equipamento, táticas e atalhos para as receitas.

**Forja** usa as 14 receitas do próprio mod. Mostra quantidades na mochila, materiais em falta, onde buscá-los, estação e condição do mundo. Os atalhos levam à receita. A fabricação acontece na estação do jogo.

**Provas** registra o avanço por personagem. O intervalo entre acertos que concedem progresso é de 18 ticks, cerca de 0,3 s a 60 ticks/s. Um mesmo golpe pode cumprir várias condições. Bonecos de treino, alvos amigáveis e ecos não dão progresso.

| Selo | Quando abre | Prova | Eco |
|---|---|---|---|
| Bosque | Início | Acerte 6 vezes | Ferrão Real |
| Maré | Início | Acerte 10 vezes enquanto sobe ou cai | Maré Astral |
| Brasa | Olho de Cthulhu ou Hardmode | Acerte 8 vezes abaixo de meia mana | Sol de Vidro |
| Eclipse | Esqueletron ou Hardmode | Acerte 12 vezes à noite | Lua Cativa |
| Aurora | Um mecânico ou Plantera | Acerte 9 vezes a 14 blocos ou mais | Meridiano |
| Éter | Plantera | Alterne escolas em até 5 s por 6 vezes | Coroa do Vazio |

**Tear** mostra os seus dois vínculos. Os dois primeiros selos são equipados automaticamente. Troque-os na página de cada prova. O vínculo I dispara um eco de potência reduzida ao completar quatro marcas. Um acerto válido dá uma marca, ou duas ao trocar de escola dentro de cinco segundos. As marcas expiram fora da sequência.

- **Tear da Chuva** — 3 safiras, 4 estrelas caídas e 10 madeiras na bigorna. Requer dois selos para usar. Alterna as duas magias escolhidas.
- **Tear da Alvorada** — entregue o Tear da Chuva, 12 fragmentos de cristal e 6 almas da noite numa bigorna de mithril ou oricalco no Hardmode.
- **Tear do Zênite** — combine o Tear da Alvorada com 14 fragmentos de Nebulosa e 6 de Poeira Estelar no Manipulador Antigo depois do Cultista.

Ao dominar os seis selos, todos os Teares ganham **Confluência**. A cada quarto uso, os dois feitiços saem juntos com potência parcial. Experimente Aurora com Maré em corredores ou Eclipse com Brasa contra alvos móveis.

**Opções** reúne perfis, controles de luz, tremor, flashes, áudio de impacto e efeitos nas armas originais. Para evitar sobreposição com outro mod, ajuste também **Configuração de mods → Arcane Ascension → Regras do mundo**. Desativar os ajustes das armas originais restringe seus bônus, provas e ecos às armas do Arcane.

[Versão 0.3.0 preservada](docs/guia-0.3.0.md) · [Ordem #1](https://github.com/paulofernando2770-star/Arcane-assencion/issues/1) · [Instalação no Bunny Loader](https://github.com/JonataOliveiraa/Bunny-Loader/wiki/Installing-Mods)
