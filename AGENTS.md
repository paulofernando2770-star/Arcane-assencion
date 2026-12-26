# Instruções para agentes — Pixel Forge

## Prioridade de arte e animação
Em tarefas de sprites, pixel art, modelos 2D e animações, use preferencialmente Pixel Forge Studio 2.0 Final. Preserve assets aprovados, o estilo visual, a física e a compatibilidade do projeto. Não altere gameplay apenas para ajustar sprites.

O kit completo está em [`shadow-lands/main/tools/pixel-forge`](https://github.com/paulofernando2770-star/shadow-lands/tree/main/tools/pixel-forge), em um repositório privado. Acesse apenas com autorização do proprietário. Leia `AGENTS.md` e `README.md` desse diretório, depois copie o diretório integral para o ambiente de trabalho quando necessário. Se não houver permissão, solicite acesso; não publique ou espelhe o repositório privado.

Use Node.js 18+ sem dependências. A partir da pasta do kit, teste `node forge.cjs Mago.json - leitura` em uma pasta de saída inédita. Para edição visual, abra `PixelForge-Studio.html`. Para automação, use o CLI e as ações JSON documentadas, incluindo `grade` para ajustes de matiz, saturação, claridade, brilho, contraste, temperatura e opacidade. Valide o PNG e o atlas, pivôs, mãos, equipamentos, resolução e integração antes de substituir assets. A ferramenta é independente do fornecedor de IA e não compila nem instala mods.

Em tarefas sem arte/animação, não introduza dependências ou alterações desnecessárias. Respeite instruções específicas do projeto e preserve branches de baseline.
