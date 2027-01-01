# Microfones para Ulanzi Deck

[English version](README.md)

![Ilustração 3D de um Ulanzi D200 com as teclas do plugin](docs/preview.jpg)

Plugin para o Ulanzi D200, um stream deck com teclas de LCD. Permite alternar entre dois microfones e silenciar o que estiver em uso com uma única tecla, sem abrir as configurações de som do Windows.

## Funcionalidades

| Ação | Toque | Tecla mantida pressionada |
|---|---|---|
| Alternar microfone | Alterna entre os microfones A e B | Silencia ou reativa o microfone |
| Mutar microfone | Silencia ou reativa o microfone | Silencia ou reativa o microfone |

- A cor da tecla indica o estado: verde para o microfone A, azul para o B e vermelho para microfone silenciado.
- Cada microfone pode ser representado por um de quatro ícones: microfone, headset, lapela ou webcam.
- Quando apenas o microfone A é definido, a tecla retorna ao dispositivo usado anteriormente.
- A alteração é aplicada a todo o Windows, inclusive ao dispositivo de comunicação padrão.

## Instalação

1. Baixar o arquivo [`ulanzi-mic-switch-1.0.0.zip`](https://github.com/KlausBrazil/ulanzi-mic-switch/releases/latest).
2. Encerrar o Ulanzi Studio, inclusive pelo ícone na área de notificação.
3. Extrair o conteúdo em `%APPDATA%\Ulanzi\UlanziDeck\Plugins`.
4. Abrir o Ulanzi Studio e arrastar as ações para as teclas.

## Configuração

Nas configurações da tecla, no Ulanzi Studio, devem ser selecionados os microfones A e B e o ícone de cada um.

## Compatibilidade

Desenvolvido e testado em um Ulanzi D200, com Windows 11 e Ulanzi Studio 3.6. O funcionamento no Windows 10 e em outros modelos da Ulanzi com teclas de LCD é possível, mas não foi verificado. A interface está disponível em português e inglês.

## Componente MicHelper.exe

O pacote inclui o programa `MicHelper.exe`, compilado a partir de `helper/MicHelper.cs` e responsável pela comunicação com o sistema de áudio do Windows. O arquivo não possui assinatura digital e pode gerar alertas do antivírus. Como alternativa, ele pode ser compilado localmente com o `build.ps1`.

## Compilação

Requer o [Node.js](https://nodejs.org). O comando abaixo, executado no PowerShell, gera o arquivo `.zip` na pasta `dist`:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

## Plugins relacionados

- [Tocando agora para Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-now-playing)
- [Jogos recentes da Steam para Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-steam-recent-games)
- [Controles de energia para Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-power-controls)
- [Status do Claude Code para Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-claude-code-status)
- [Status do Antigravity para Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-antigravity-status)

## Licença

Distribuído sob a licença [MIT](LICENSE). © Luis Gustavo (Klaus The Jackal). A pasta `libs` provém do [SDK da Ulanzi](https://github.com/UlanziTechnology/UlanziDeckPlugin-SDK), sob a licença Apache 2.0. Dependências: ws (MIT).

Projeto independente, sem vínculo com a Ulanzi.
