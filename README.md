# Turbo Tuga 3D — Starter Kit (Unity)

Um kit inicial completo para criar um runner/aventura 3D com fases (cidade, floresta), coleta de moedas, loja (escudo e ferramentas), inimigos básicos e **monetização por anúncios (Android/iOS)**. Inclui fallback para WebGL (Unity Play) — anúncios **não são suportados** oficialmente em WebGL; aqui mostramos mensagens simuladas para não quebrar o jogo.

> Recomendado: **Unity 2022.3 LTS** (ou mais novo LTS). Tipos de projeto: *3D (URP ou Built-in)*.  
> Plataformas: Android/iOS/Windows/WebGL. **Ads Mobile** (Android/iOS).

## Como usar

1. Crie um projeto novo no Unity (2022.3 LTS).  
2. Feche o Unity. Copie a pasta `Assets` deste kit para dentro do seu projeto (substitua se pedir).  
3. Abra o projeto no Unity.  
4. Abra a cena **Main** (será criada por script ao dar Play, se ela não existir).  
5. No menu `File → Build Settings` adicione a cena atual.  
6. Pressione **Play** para testar.

### WebGL (Unity Play)
- Instale o módulo **WebGL Build Support** pelo Unity Hub.  
- `File → Build Settings → WebGL → Build`. Isso gera a pasta de build.  
- Envie o build para **Unity Play** (https://play.unity.com/).  
- **Atenção:** o SDK de Ads da Unity não dá suporte a WebGL. O jogo apresenta uma UI informativa simulando ads (sem receita) e desativa chamadas reais em WebGL.

### Android/iOS com Anúncios
1. Abra **Package Manager** e instale **Advertisement with Mediation** (ou `com.unity.ads`).  
2. Em **Services** conecte seu projeto ao **Unity Dashboard**, crie os *Game IDs* e *Placements* (Rewarded e Interstitial).  
3. No inspetor do objeto `AdManager`, preencha os Game IDs/Placements.  
4. Faça build para Android/iOS. **Test Mode** habilitado até validar.

## Controles
- **WASD/Setas** para mover. **Espaço** p/ pular. **Shift** corre. **E** usa ferramenta. **Q** liga escudo (se comprado).

## Estrutura
- `Assets/Scripts/Gameplay`: jogador, moedas, inimigos, obstáculos, power-ups, loja.
- `Assets/Scripts/Systems`: gerenciadores, anúncios, salvamento, carregamento de fases e geração procedural simples.
- `Assets/Textures/Logo.png`: seu mascote (usado em UI/loja).

## Loja (Coins → Itens)
- **Escudo** (absorve dano/obstáculos por tempo).
- **Ferramenta** (quebra certos obstáculos, abre atalhos).
- **Velocidade+** temporária.

## GitHub
```bash
git init
git add .
git commit -m "Turbo Tuga 3D starter kit"
git branch -M main
git remote add origin https://github.com/<seu-usuario>/turbo-tuga-3d.git
git push -u origin main
```

---

Feito para começar rápido. Personalize cenas, materiais e inimigos conforme sua criatividade!

## Ferramentas automáticas
- Menu `TurboTuga/Generate Scenes` → gera **ForestScene** e **CityScene** como cenas prontas (usa primitivos e procedural).
- Menu `TurboTuga/Setup/Generate Prefabs` → cria um prefab de placeholder da tartaruga em `Assets/Prefabs`.
- Menu `TurboTuga/Build` → opções para gerar **WebGL** ou **Android** builds automaticamente.
- Script `git_push.sh` para inicializar e enviar ao GitHub (requere GITHUB_TOKEN env var).


---

# Full Release
Veja `README_FINAL.md` para o conteúdo final e instruções de publicação.
