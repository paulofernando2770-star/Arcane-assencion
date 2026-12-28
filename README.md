# Arcane Ascension 0.3.0 · Oitava

Expansão de magia para Terraria Mobile com Bunny Loader. Oito cajados, duas relíquias, seis escolas de magia e um Atlas em português acompanham o personagem até depois do Senhor da Lua.

**[Baixar o mod em .bl](https://github.com/paulofernando2770-star/Arcane-assencion/raw/cc7905729c9f04a4e2850ff092cb2aad5a443c79/entregas/ArcaneAscension-0.3.0.bl)** · [Mesmo pacote em .zip](https://github.com/paulofernando2770-star/Arcane-assencion/raw/cc7905729c9f04a4e2850ff092cb2aad5a443c79/entregas/ArcaneAscension-0.3.0.zip) · [Relatório de testes](docs/validacao.md)

Versão de teste. A compilação no aplicativo Android, o desempenho em aparelho físico e a execução com Split ainda precisam de confirmação. O pacote leva o código em C# para compilação pelo próprio Bunny Loader.

## Instalar no celular

1. Faça uma cópia do personagem e do mundo e guarde o pacote 0.2.0. A atualização reutiliza o identificador original e o aplicativo pode pedir confirmação para substituí-lo.
2. Baixe apenas um dos arquivos acima. Mantenha o arquivo fechado. Se o celular mostrar uma página do GitHub, toque em **Download raw file**.
3. No Bunny Loader, abra **Pacotes → Importar pacote → Escolher arquivo** e selecione o arquivo baixado. Ative **Arcane Ascension 0.3.0**.
4. Para o primeiro teste, deixe só este mod ativo. Toque em **Jogar** ou reinicie o jogo pelo menu de mods. Após confirmar a abertura, repita com o Split ativado em uma cópia do mundo.
5. Na bancada, crie o **Atlas Arcano** com 5 madeiras e o **Broto Celeste** com 12 madeiras e 2 estrelas caídas. A descrição do livro acompanha o progresso do mundo. Use o livro para alternar o perfil de efeitos.

O arquivo **Code → Download ZIP** do repositório inclui testes e documentação e não serve para importar no aplicativo. Para voltar à versão anterior, reimporte o pacote 0.2.0 e restaure o backup do mundo e do personagem.

## Escolas de magia

![Seis selos, cajados, projétil e acessórios do pacote](docs/escolas.png)

A imagem apresenta as máscaras antes da coloração e uma seleção dos sprites. Da esquerda para a direita, os selos representam Maré, Brasa, Bosque, Aurora, Eclipse e Éter. No jogo, a Maré acompanha o voo com ondas azuis, a Brasa sobe em faíscas, o Bosque intercala folhas verdes, a Aurora alinha feixes dourados, o Eclipse faz uma curva violeta e o Éter desenha fragmentos turquesa.

## Caminhos de criação

| Cajado | Dano / mana / intervalo em ticks | Ingredientes e estação | Uso |
|---|---|---|---|
| Broto Celeste | 10 / 4 / 28 | 12 madeiras e 2 estrelas caídas na bancada | Acelera nos primeiros 20 ticks |
| Ferrão Real | 18 / 7 / 26 | 7 esporos da selva, 5 ferrões e 1 Brilho da Lua na bigorna | Atravessa até 3 alvos |
| Lua Cativa | 28 / 9 / 27 | 1 livro, 18 ossos e 3 estrelas caídas na bigorna após Esqueletron | Faz curvas fechadas |
| Maré Astral | 40 / 11 / 22 | 12 fragmentos de cristal, 7 almas de luz e 3 corais na bigorna no Hardmode | Acelera e acompanha o alvo |
| Meridiano | 55 / 13 / 21 | 12 barras sagradas e 8 almas de luz na bigorna avançada após um mecânico | Perfura até 5 alvos alinhados |
| Sol de Vidro | 74 / 15 / 19 | 9 ectoplasmas, 7 barras de clorofita e 2 rubis na bigorna avançada após Plantera | Curva suave e até 3 alvos |
| Coroa do Vazio | 106 / 16 / 16 | 16 fragmentos de Nebulosa no Manipulador Antigo após o Cultista | Busca alvos e perfura até 2 |
| Oitava | 148 / 19 / 15 | 18 fragmentos de Nebulosa, 10 barras de Luminita e 3 diamantes no Manipulador Antigo após o Senhor da Lua | Ricocheteia uma vez e alcança até 4 alvos diferentes |

**Lente de Orvalho.** Após o Olho de Cthulhu, combine 2 lentes, 1 cristal de mana e 2 Brilhos da Lua na bigorna. Abaixo de metade da mana, a Lente multiplica o custo das magias reconhecidas por 0,88.

**Pêndulo do Meridiano.** Após o primeiro chefe mecânico, leve 8 barras sagradas, 5 almas da luz e 5 almas da noite à bigorna avançada. Conjurações que gastam mana geram até 3 marcas de 2% de dano, com intervalo mínimo de 14 ticks e duração renovável de 150 ticks. O Atlas mostra a carga.

## Personalizar

O padrão é **Equilibrado** e o tremor começa desligado. Em **Configuração de mods → Arcane Ascension**, ajuste os efeitos em **Sentidos arcanos**. Reduzir flashes corta luzes, partículas, brilho difuso e tremor adicionais e suaviza as marcas. Os efeitos nativos do jogo continuam ativos.

| Perfil | Desenhos extras por tick | Partículas | Luzes | Impactos visuais |
|---|---:|---:|---:|---:|
| Leve | 18 | 2 | 0 | 1 |
| Equilibrado | 64 | 10 | 4 | 2 |
| Cinematográfico | 128 | 22 | 9 | 4 |

Se outro mod ajustar as mesmas armas, desligue **Ajustar as 75 armas originais** em **Regras do mundo**. Isso também restringe os bônus dos dois acessórios aos cajados do Arcane. Os efeitos nas armas originais têm uma chave separada.

[Ordem de trabalho #1](https://github.com/paulofernando2770-star/Arcane-assencion/issues/1) · [Versão preservada](https://github.com/paulofernando2770-star/Arcane-assencion/tree/baseline/arcane-0.2.0) · [Guia de instalação do Bunny Loader](https://github.com/JonataOliveiraa/Bunny-Loader/wiki/Installing-Mods)
