# Relatório de entrega · Arcane Ascension 0.3.0

[Guia e downloads](guia-0.3.0.md) · [Ordem #1](https://github.com/paulofernando2770-star/Arcane-assencion/issues/1)

## Ponto de partida

O repositório estava vazio. O conteúdo do ZIP 0.2.0 enviado pelo autor foi preservado em [cba153c](https://github.com/paulofernando2770-star/Arcane-assencion/commit/cba153c2e64d70eb549fed79d0cd67f485f17ca7), na branch `baseline/arcane-0.2.0`. A entrega está em `feature/arcane-0.3.0`. O UID, o ID, o autor, os nomes internos dos sete cajados e respectivos projéteis, o Atlas e os 23 PNGs do original foram mantidos.

O original concentrava a lógica num único arquivo, com dois perfis em memória. O efeito de um disparo podia ser escolhido pela arma na mão quando o projétil surgia. Isso afetava projéteis indiretos e trocas de equipamento. A versão 0.3.0 verifica a origem do disparo. Projéteis indiretos sem item identificável ficam com os efeitos normais.

## O que mudou

| Arquivo | Responsabilidade |
|---|---|
| [ArcaneAscension.cs](../mod/ArcaneAscension.cs) | Preferências do cliente, regras do mundo, custo de mana, marcas temporárias e tremor opcional |
| [Schools.cs](../mod/Schools.cs) | Tabela das 57 armas originais mais 18, filtradas por ID e classe mágica. Bônus multiplicativos de até 9% de dano, 5% de velocidade de uso e 8% de economia de mana |
| [Wands.cs](../mod/Wands.cs) | Oito cajados e dois acessórios. Busca de alvo em até 440 pixels a cada oito atualizações nos quatro projéteis guiados. A Oitava usa um único ricochete e sinaliza a alteração da trajetória para a rede |
| [Atlas.cs](../mod/Atlas.cs) | Recomendações em português segundo o mundo, próximo objetivo, acessórios equipados e alternância de perfil |
| [Effects.cs](../mod/Effects.cs) | Seis famílias com selos, trajetórias visuais, luz, pulsos e áudio. Limites de gasto globais por tick, 12 pulsos reaproveitados, descarte fora da câmera e limpeza ao sair do mundo |

O tremor dura até cinco ticks, com deslocamento horizontal máximo de 1,75 pixel e pelo menos 25 ticks entre ativações. Há intervalo mínimo de sete ticks entre sons de impacto adicionais e limite de duas instâncias por estilo de som. As armas originais conservam o áudio de disparo. Os cajados do Arcane usam os novos sons de conjuração.

As armas originais mantêm os seus projéteis, IA e desenho. As regras ignoram itens ausentes da tabela e itens que perderem a classe mágica. O ajuste real pode variar por arredondamento do Terraria, bônus, modificadores e efeitos de outros mods. As marcas do Pêndulo são temporárias. Não foi adicionado um formato de save.

## Verificações concluídas

- **Integridade** — arquivo gerado com [pack.py do Bunny Loader](https://github.com/JonataOliveiraa/Bunny-Loader/blob/8b8c6eb328e5b973ba3b6860bde32b2cbd1b8ec3/tools/mods/pack.py). 62 arquivos com manifesto na raiz, cópias .bl e .zip idênticas. Os dois downloads foram relidos pela API do GitHub e conferidos byte a byte. Os testes, scripts, referências e binários externos ficam fora.
- **API** — 57 assinaturas de métodos sobrescritos e todas as condições de receita confrontadas com o [código público do Bunny Loader](https://github.com/JonataOliveiraa/Bunny-Loader/tree/8b8c6eb328e5b973ba3b6860bde32b2cbd1b8ec3). A revisão corrigiu a importação de `Microsoft.Xna.Framework.Graphics.Color` no Atlas e nos projéteis e verificou que `Texture2D` é um tipo por valor.
- **Regras em .NET 10** — a suíte compila os cinco arquivos do mod com substitutos do jogo. Uma segunda execução usou diretamente `StatModifier`, `TooltipLine`, `ConfigScope` e `ConfigSaveResult` do projeto oficial. Ambas passaram. O trecho oficial isolado emitiu um aviso CS0649 para `TooltipLine.RoleColor`, preenchido fora desse recorte no aplicativo.
- **Jogo simulado** — 75 entradas de balanceamento, composição com bônus preexistentes, 11 receitas registradas, oito trajetórias, parede e visão, reflexão única, limite de marcas, expiração, limiar da Lente, 12 estados do Atlas e três perfis. A progressão do dano nominal por intervalo foi verificada sem defesa, crítico ou recarga de mana.
- **Efeitos** — 250 solicitações simultâneas de impacto por perfil, 750 no total, com limites de desenhos, luzes, partículas e áudio. Conferidos também o modo de flashes reduzidos, a conservação do sprite principal e a autoria do disparo após trocar de item. Estes testes contam operações, sem medir FPS ou aparência final.
- **Conteúdo** — seis novos selos, seis máscaras de rastro, brilho, quatro sprites de equipamento e projétil, doze sons OGG mono de 32 kHz. Os áudios foram decodificados com FFmpeg. Picos individuais entre 0,513 e 0,647 da escala máxima. Mistura simultânea ainda precisa de audição no jogo.
- **Split** — verificados o manifesto do [Split 1.3.7](https://github.com/JonataOliveiraa/Bunny-Loader-CSharp-Mods/releases/tag/mod-Split-v1.3.7), identificadores distintos e ausência de dependência obrigatória. A leitura de metadados do Split indicou referência a BunnyLoader 2.0.0.0. A suíte simulou presença do Split, exclusão de armas e projéteis estrangeiros e a desativação independente de ajustes e efeitos. Isso não comprova compatibilidade de execução.

## Validação pendente

A versão mais recente do app foi indicada pelo autor, mas a DLL daquela instalação e um Android com o jogo não estavam disponíveis. O código público pode estar adiante do APK. Falta confirmar compilação com a referência exata, importação, áudio, desenho, toque, equilíbrio de uma campanha real, persistência após reinício, FPS, multiplayer e interação com Split e demais mods. Estes resultados não foram presumidos.

1. Testar o pacote atualizado em uma cópia de mundo novo e de mundo avançado com personagens separados. Confirmar a recompilação e os itens antigos ao atualizar a 0.2.0.
2. Criar o Atlas e o Broto na bancada. Alternar os três perfis e reiniciar. Conferir leitura em tela pequena, tremor desligado por padrão e flashes reduzidos.
3. Provar cada cajado contra alvo imóvel, grupo e inimigo com parede no caminho. Na Oitava, observar um ricochete e o fim na segunda parede. Conferir o custo da Lente e o desaparecimento das marcas após 2,5 segundos a 60 ticks/s.
4. Repetir na mesma arena com Split 1.3.7. Comparar uma arma original, uma do Arcane e uma do Split com regras ligadas e desligadas. Verificar projéteis após trocar de item e efeitos indiretos. Testar em rede separadamente.
5. Comparar a mesma cena com efeitos desligados nas armas originais e com cada perfil, alternando a ordem. Anotar aparelho, versões, duração, quedas, temperatura e estabilidade. Havendo erro, preservar o primeiro diagnóstico do compilador ou log.

## Reproduzir no computador

Use o .NET 10 e o Python 3. Para o teste com arquivos oficiais, defina `BUNNY` como caminho absoluto do checkout acima, `ORIGINAL` como o ZIP 0.2.0 e `SPLIT` como o pacote 1.3.7. Para a compilação vinculada à instalação, `BUNNY_DLL` deve apontar para a [referência extraída do próprio APK](https://github.com/JonataOliveiraa/Bunny-Loader/wiki/Setup-on-PC), fora do repositório.

```sh
dotnet run --project tests/Rules.csproj -c Release
python3 -B tests/audit.py
dotnet run --project tests/Rules.csproj -c Release -p:BunnySource="$BUNNY"
python3 -B tests/audit.py --loader "$BUNNY" --original "$ORIGINAL" --split "$SPLIT"
dotnet build ArcaneAscension.csproj -c Release -p:BunnyReference="$BUNNY_DLL"
```

A última linha requer a DLL real e fica como etapa pendente. Os identificadores usados apenas pelos testes estão em [ItemIDs.cs](../tests/ItemIDs.cs), com nomes conferidos na [tabela do TEdit](https://github.com/TEdit/Terraria-Map-Editor/blob/543a84f71f79848b0d6e167afb0e0ed48a117f47/src/TEdit.Terraria/Data/items.json). O mod consulta os IDs do próprio Terraria.

Para reempacotar sem incluir arquivos de teste, execute na raiz do repositório.

```sh
python3 -B "$BUNNY/tools/mods/pack.py" "$PWD/mod"
cp "$BUNNY/build/mods-packs/ArcaneAscension-0.3.0.bl" entregas/
cp entregas/ArcaneAscension-0.3.0.bl entregas/ArcaneAscension-0.3.0.zip
python3 -B tests/audit.py
git diff --check
```

Os geradores de arte e som estão em [art.mjs](../tools/art.mjs) e [sounds.py](../tools/sounds.py). Node.js 22, NumPy e FFmpeg são usados apenas para gerar recursos. O celular não precisa dessas ferramentas.

| Arquivo | SHA-256 |
|---|---|
| ZIP de origem | `e1f896eeeadea2753b58be95c9915b5c45ba80d00e5669f68e1f8c0c10cd47d5` |
| 0.3.0 corrigida, 108.101 bytes | `ecc9da526099900c2a364ff6497b57cf40e3a69d60096ed6b65499bc6f088d5e` |
| Split 1.3.7 verificado | `61fa90c808818609b54b0ab16c0818b70716d248e4a9ae55da1578acc723cc32` |
