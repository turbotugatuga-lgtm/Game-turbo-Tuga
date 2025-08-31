# Unity Dashboard & Ads — Guia passo-a-passo

1. Acesse https://dashboard.unity.com/ e faça login.  
2. Crie um novo **Project**. Defina nome e plataforma (Android/iOS).  
3. No projeto, vá em **Monetization / Ads**. Habilite Ads e configure **Game IDs** para Android e iOS.  
4. Crie **Placements**: Interstitial e Rewarded. Anote os IDs.  
5. No Unity Editor, abra `Window → General → Services` e conecte seu projeto ao Unity Dashboard.  
6. No `~GameSystems` (ou adicione em cena um objeto com AdManager) preencha os campos `androidGameId`, `iOSGameId`, `interstitialPlacement`, `rewardedPlacement`. Marque `testMode` enquanto testa.  
7. Build e teste no dispositivo real. Revise logs via Logcat (Android) e Console (iOS).
