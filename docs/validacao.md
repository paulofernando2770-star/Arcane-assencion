# Testes da 0.4.0 · Grimório Vivo

[Como instalar e jogar](../README.md) · [Histórico de testes da 0.3.0](validacao-0.3.0.md)

## Resultado

O pacote foi montado com o [empacotador oficial](https://github.com/JonataOliveiraa/Bunny-Loader/blob/8b8c6eb328e5b973ba3b6860bde32b2cbd1b8ec3/tools/mods/pack.py). Contém C# e recursos para o Bunny Loader compilar no celular. A referência binária do APK de destino ficou indisponível. A execução no Android segue pendente.

- Arquivo de 229.848 bytes, nas extensões .bl e .zip, com 79 arquivos e manifesto na raiz. Downloads recuperados pela API do GitHub, comparados byte a byte e validados com unzip. Os 23 PNGs originais e as 57 armas da 0.2.0 continuam presentes. Nenhuma DLL, prévia ou ferramenta de teste entra na distribuição.
- SHA-256 dos dois pacotes — `4a5b07dcdf809207701b5946638a112cf2af2f361b594125e514d3196b29eb13`.
- Branch `feature/arcane-0.4.0` derivada de `92fec7a` da 0.3.0. O pacote anterior e a base 0.2.0 continuam disponíveis.

## Verificações executadas

| Área | Evidência |
|---|---|
| API | Conferidas 79 assinaturas de métodos sobrescritos e as condições de receitas contra o código público do Bunny Loader no commit [8b8c6eb](https://github.com/JonataOliveiraa/Bunny-Loader/tree/8b8c6eb328e5b973ba3b6860bde32b2cbd1b8ec3). A comparação de assinaturas não verifica cada membro gerado a partir do jogo. |
| Regras | Duas execuções aprovadas no .NET 10, uma com interfaces simuladas e outra com código oficial para modificadores, configuração, interface, eventos de toque e serialização. Os demais componentes, como colisões do mapa, permanecem simulados. |
| Feitiços | Oito desenhos principais distintos, seis efeitos para magias nativas, abertura de folhas, videira, retorno ao jogador em movimento, crista da onda, raio e obstáculos, explosão, três pulsos, ricochete e prevenção de cópias por jogadores remotos. |
| Campanha | 12 estados de mundo, requisitos dos selos em fases distintas, 30 pares ordenados, alternância, quarto disparo, limitação de ecos, alvos excluídos e expiração. Conferidas as 14 receitas e a soma de pilhas na mochila. |
| Persistência | Entrada sem dados prévios, gravação e leitura das provas e vínculos por TagCompound e TagJson oficiais. Verificadas entradas parciais, índices inválidos e limites das contagens. O teste usa memória e não abre o arquivo real de um personagem. |
| Livro | 36 páginas em 1024 × 512, 825 × 276 e 1280 × 576 unidades de interface. Região de toque registrada, navegação por eventos simulados com UserInterface e UIElement oficiais, ajuste de perfil, seleção, fechamento manual e por morte. A suíte desativa apenas o intervalo inicial de 200 ms de bloqueio de cliques durante a simulação. |
| Efeitos | Teste de 750 pedidos de impacto concentrados, com limites para desenhos adicionais, luzes, partículas e áudio. O efeito principal independe do orçamento de decoração. Os números de operações não medem FPS. |
| Outros mods | Identificadores e manifesto do Split 1.3.7 conferidos. Testados filtros de item e projétil externo, presença simulada de Split e alternância das opções. A execução conjunta ainda precisa de um aparelho. |

A compilação com arquivos oficiais isolados emitiu os avisos CS0649 para os campos internos `TooltipLine.RoleColor` e `GameInterfaceLayer.Native`, que o restante do aplicativo preenche. A suíte independente passou sem avisos.

## Como reproduzir

Use a raiz do projeto, SDK .NET 10 e Python 3. Para a segunda modalidade, defina BUNNY como o caminho absoluto do checkout oficial citado acima. ORIGINAL e SPLIT são caminhos dos pacotes de referência. A DLL do APK fica fora do repositório.

```sh
dotnet run --project tests/Rules.csproj -c Release
python3 -B tests/audit.py
dotnet run --project tests/Rules.csproj -c Release -p:BunnySource="$BUNNY"
python3 -B tests/audit.py --loader "$BUNNY" --original "$ORIGINAL" --split "$SPLIT"
git diff --check
```

A verificação restante com a referência do APK é `dotnet build ArcaneAscension.csproj -c Release -p:BunnyReference="$BUNNY_DLL"`. A [documentação do Bunny Loader](https://github.com/JonataOliveiraa/Bunny-Loader/wiki/Setup-on-PC) explica como obter a referência correspondente.

## Arte e prévias

[Spells.cs](../mod/Spells.cs) controla trajetórias e colisões. [SpellArt.cs](../mod/SpellArt.cs) seleciona os quadros de nove sequências de oito poses. [Workshop.cs](../mod/Workshop.cs) alimenta a Forja e registra as receitas. [Grimoire.cs](../mod/Grimoire.cs) separa os dados persistentes das marcas de combate.

As prévias usam [Preview.cs](../tests/Preview.cs) para registrar as chamadas de desenho e o posicionamento dos elementos reais do livro em simulação. O visualizador usa Node 22+, @napi-rs/canvas e FFmpeg. As trajetórias são mostradas em câmera lenta, com escala ajustada por quadro da galeria, em uma arena sintética. Fonte, painéis, iluminação e leitura em movimento podem diferir no celular.

```sh
node tools/motion.mjs
ARCANE_PREVIEW=/tmp/arcane-demo dotnet run --project tests/Rules.csproj -c Release -p:BunnySource="$BUNNY"
node tools/preview.cjs /tmp/arcane-demo
ffmpeg -y -framerate 30 -i /tmp/arcane-demo/f%03d.png -filter_complex "[0:v]fps=20,scale=960:-2:flags=lanczos,split[s0][s1];[s0]palettegen=stats_mode=diff[p];[s1][p]paletteuse=dither=bayer:bayer_scale=3:diff_mode=rectangle" -loop 0 docs/feiticos.gif
cp /tmp/arcane-demo/book1.png docs/atlas.png
python3 -B "$BUNNY/tools/mods/pack.py" "$PWD/mod"
cp "$BUNNY/build/mods-packs/ArcaneAscension-0.4.0.bl" entregas/
cp entregas/ArcaneAscension-0.4.0.bl entregas/ArcaneAscension-0.4.0.zip
python3 -B tests/audit.py
```

## Roteiro no Android

1. Atualizar uma cópia da instalação 0.3.0. Confirmar entrada no mundo, permanência de cajados antigos e abertura pelo botão de usar o Atlas.
2. Validar textos, posição dos botões e toques nas bordas das abas com escalas de interface diferentes. Abrir a Forja antes e depois de coletar materiais. Os números consultam a mochila, sem contar baús nem bancos.
3. Verificar um personagem novo e outro avançado. Despertar dois selos, equipar, fechar o jogo e confirmar a seleção depois de entrar novamente. Testar a passagem do quarto disparo quando todas as provas estiverem concluídas.
4. Comparar um corredor baixo, uma arena aberta e um grupo de inimigos com cada cajado. Verificar efeitos e custo de mana sem acessórios e com a Lente e o Pêndulo. Validar os três perfis, flashes reduzidos e áudio.
5. Repetir com Split e em multiplayer. Conferir se o parceiro vê o mesmo disparo sem duplicação e se os ecos continuam vinculados ao dono. Medir FPS no aparelho em condições equivalentes. Correção visual, balanceamento de campanha, desempenho e compatibilidade real seguem em avaliação.
