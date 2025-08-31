# Unity Ads Setup — Turbo Tuga 3D

1. Acesse https://dashboard.unity.com/ e crie um projeto novo.  
2. No painel do projeto, vá para **Monetization / Ads** → habilite Ads.  
3. Adicione plataformas (Android, iOS) e copie os Game IDs.  
4. Crie Placements: `Interstitial` e `Rewarded`. Anote os IDs.  
5. No Unity Editor: `Window → General → Services` → conecte este projeto ao Dashboard (Project ID).  
6. No objeto `~GameSystems` (criado pelo Bootstrap) ou no componente `AdManager` na cena, cole os Game IDs e nomes dos placements.  
7. Mantenha `testMode` habilitado durante os testes.  
8. Teste em dispositivo real (Android/iOS). Veja logs e verifique chamadas de init/load/show.

## Observação WebGL
- Unity Ads **não é suportado em WebGL**. No WebGL, o `AdManager` do projeto exibirá mensagens simuladas.
- Para monetizar WebGL em navegadores, considere redes externas (ex.: AdInPlay, or custom server-side placements), mas isto exige integrações adicionais.
