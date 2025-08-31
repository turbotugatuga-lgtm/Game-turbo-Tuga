# Turbo Tuga 3D — Full Release (Ready-to-Build)

Turbo Tuga 3D é um jogo de aventura/runner 3D com coleta de moedas, loja, power-ups, inimigos e fases geradas proceduralmente.
O projeto inclui cenas prontas (Floresta e Cidade), scripts de gameplay, sistema de anúncios com fallback para WebGL, e ferramentas para build automático.

## Conteúdo do pacote
- `Assets/` — scripts, editor tools, prefabs, texturas (inclui `Logo.png`)
- `Assets/Scenes/ForestScene.unity` e `CityScene.unity` — geráveis via menu `TurboTuga/Generate Scenes`
- `Assets/Prefabs/TurtlePlaceholder.prefab` — placeholder do personagem (gerável via menu)
- `Assets/Editor/` — ferramentas para gerar cenas e builds automáticos
- `Builds/` — saída de builds (gerada localmente)
- `Docs/` — guias: Unity Ads, Publicação em Stores, Dashboard, notas
- `git_push.sh` — script para enviar ao GitHub (requere GITHUB_TOKEN)  
- `README.md` — este arquivo

## Como começar (resumo)
1. Abra Unity Hub → crie um novo projeto 3D (Unity 2022.3 LTS recomendado).  
2. Copie a pasta `Assets` do pacote para o projeto criado.  
3. Abra o Unity e rode: `TurboTuga → Generate Scenes → Forest Scene` e `City Scene`.  
4. Em `TurboTuga → Setup → Generate Prefabs` gere o placeholder do personagem.  
5. Teste com **Play**. Ajuste prefabs e assets reais conforme preferir.

## Build
- WebGL: instale módulo WebGL e use `TurboTuga → Build → Build WebGL (Auto)`.
- Android: instale módulo Android, configure `Player Settings` e rode `TurboTuga → Build → Build Android (Auto)`.

## Licença e Créditos
- Este projeto é um *starter kit* criado para acelerar o desenvolvimento do jogo Turbo Tuga.
- Texturas e assets de exemplo são placeholders. Substitua por assets com licença adequada antes de publicar comercialmente.
- Não inclui tokens/credenciais pessoais — você precisa inserir os seus (GitHub, Unity Ads, Google Play, Apple).

Boa sorte — e se quiser, eu te guio durante a publicação passo-a-passo!
