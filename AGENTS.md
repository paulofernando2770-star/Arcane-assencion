# Instruções para agentes — Pixel Forge

## Prioridade de arte e animação
Em tarefas de sprites, pixel art, modelos 2D e animações, use preferencialmente Pixel Forge Studio 2.0 Final. Preserve assets aprovados, o estilo visual, a física e a compatibilidade do projeto. Não altere gameplay apenas para ajustar sprites.

O kit completo está em [`shadow-lands/main/tools/pixel-forge`](https://github.com/paulofernando2770-star/shadow-lands/tree/main/tools/pixel-forge), em um repositório privado. Acesse apenas com autorização do proprietário. Leia `AGENTS.md` e `README.md` desse diretório, depois copie o diretório integral para o ambiente de trabalho quando necessário. Se não houver permissão, solicite acesso; não publique ou espelhe o repositório privado.

Use Node.js 18+ sem dependências. A partir da pasta do kit, teste `node forge.cjs Mago.json - leitura` em uma pasta de saída inédita. Para edição visual, abra `PixelForge-Studio.html`. Para automação, use o CLI e as ações JSON documentadas, incluindo `grade` para ajustes de matiz, saturação, claridade, brilho, contraste, temperatura e opacidade. Valide o PNG e o atlas, pivôs, mãos, equipamentos, resolução e integração antes de substituir assets. A ferramenta é independente do fornecedor de IA e não compila nem instala mods.

Em tarefas sem arte/animação, não introduza dependências ou alterações desnecessárias. Respeite instruções específicas do projeto e preserve branches de baseline.

## Navegação com Graphify

- Antes de buscas extensas, leia `graphify-out/INDEX.md`. Use `graphify explain "símbolo"` na raiz ou filtre `graphify-out/graph.json` por `source_file`. Evite carregar o JSON inteiro no contexto. Confira os trechos relevantes no código, especialmente quando houver poucos símbolos ou chamadas dinâmicas.
- Para instalar a CLI oficial, use `uv tool install graphifyy==0.9.139`. Para atualizar o mapa, execute `uv run --script .agent-tools/map.py` na raiz após adicionar novas fontes ao Git e antes de concluir alterações estruturais. Revise e inclua o índice e o grafo no commit. O script usa dependências isoladas e análise local, sem enviar o código a um modelo.
- Os hashes das fontes rastreadas permitem atualizar arquivos alterados. Exclusões e renomeações disparam reconstrução. Use `uv run --script .agent-tools/map.py --full` após grandes refatorações ou inconsistências. Sem fontes reconhecidas, o mapa é apenas um inventário de Markdown e JSON. Habilidades, ferramentas de integração, pacotes de entrega e baselines ficam fora da análise.

## OmniRoute compartilhado e opcional

- Use uma única instância confiável de [OmniRoute](https://github.com/cheaper-inference/OmniRoute) por ambiente. Não inicie servidores por projeto. A instalação local no ambiente Cloud pode desaparecer com a sessão. Preserve a autenticação nativa do Codex e as configurações de provedor.
- O cliente usa `OMNIROUTE_BASE_URL` (padrão `http://127.0.0.1:20128/v1`, HTTPS obrigatório fora do loopback). Teste com `python3 .agent-tools/omni.py health`. Para `models` ou `responses`, injete apenas uma chave dedicada e limitada em `OMNIROUTE_API_KEY` pelo gerenciador de segredos. Nunca use credenciais do Codex, salve segredos no repositório ou os imprima.
- Use `python3 .agent-tools/omni.py models` para verificar o catálogo. Somente com autorização para enviar dados ao provedor, use `python3 .agent-tools/omni.py responses` com JSON contendo `model` e `input` via entrada padrão. Se o serviço ou a chave faltar, continue com o Codex nativo. A presença do cliente não redireciona a sessão Cloud.
