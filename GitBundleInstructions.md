# Git bundle (opcional) — importar para GitHub sem token

> Observação: aqui não incluí um `.bundle` binário real. Caso você prefira um bundle gerado localmente, execute no seu computador:
```
git clone --bare <seu-repo-local> turbo-tuga.bundle
```
Depois envie para o GitHub:
```
git clone turbo-tuga.bundle -b main TurboTuga3D
cd TurboTuga3D
git remote add origin https://github.com/SEU-USUARIO/SEU-REPO.git
git push -u origin main
```

Se você quiser, eu posso gerar as instruções e um `git` bundle script automatizado. Para criar o bundle sem expor tokens, rode no seu PC:
```
cd /path/to/project
git init
git add .
git commit -m "Turbo Tuga 3D - full release"
git bundle create turbo-tuga.bundle --all
```
