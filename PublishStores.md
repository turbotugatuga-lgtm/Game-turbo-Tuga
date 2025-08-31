# Publicação nas Stores (Google Play & App Store) — Turbo Tuga 3D

## Google Play (Android)
1. Crie uma conta Google Play Console (paga uma taxa única).  
2. No Unity: `File → Build Settings → Android → Build` → escolha AAB (recomendado).  
3. Em `Player Settings` configure: Package Name (ex: `com.seunome.turbotuga`), versão, icon, permissões.  
4. Teste o AAB no dispositivo via internal test track no Play Console.  
5. Crie a listagem (store listing), upload do AAB, screenshots e marketing assets.  
6. Configure políticas de privacidade (obrigatório se coletar dados) e categorias.  
7. Ative anúncios: conecte ao Unity Dashboard e adicione Game IDs/Placements (veja `Docs/UnityAdsSetup.md`).  
8. Publique quando estiver satisfeito.

## Apple App Store (iOS)
1. Crie Apple Developer Account (anual).  
2. No Xcode: importe o projeto Unity (Build → iOS). Abra o workspace gerado no Xcode.  
3. Configure Bundle Identifier, Signing (Apple ID provisioning profiles), Icon e Launch screens.  
4. Teste em dispositivos reais via TestFlight.  
5. Configure a listagem na App Store Connect e envie o build (Upload via Xcode).  
6. Preencha metadados, capturas de tela e política de privacidade.  
7. Publique quando aprovado.

## Notas importantes sobre anúncios e privacidade
- Declare a utilização de anúncios na política de privacidade.  
- Se usar tracking (IDFA), configure a ATT (iOS) e seja claro no consentimento.  
- Para Android, se usar AdMob/Unity Ads, configure a política de privacidade e adiciona link na Store Listing.
