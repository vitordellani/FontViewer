# FontViewer (WPF)

MVP de aplicativo Windows para visualização de fontes instaladas no sistema.

## Funcionalidades

- Painel lateral esquerdo com lista de fontes (ordem alfabética), busca, scrollbar e ícones para diferenciar fontes do sistema (🖥) e do usuário (👤).
- Área principal com:
  - Campo de texto editável para inserir conteúdo de pré-visualização.
  - Pré-visualização em tempo real usando a fonte selecionada.
  - Controles de tamanho (12–72), cor, negrito/itálico e alternância de fundo claro/escuro.
  - Botão para copiar o nome da fonte e para exportar a pré-visualização como PNG.

## Tecnologias

- C# com WPF (.NET 8, `UseWPF`).
- Listagem de fontes usando `System.Drawing.Text.InstalledFontCollection` com fallback para `Fonts.SystemFontFamilies` (WPF).
- Renderização nativa WPF (DirectWrite sob o capô).

## Como executar

1. Instale o .NET SDK (https://aka.ms/dotnet/download).
2. Abra este diretório em um terminal e execute:
   - `dotnet restore`
   - `dotnet build`
   - `dotnet run`

Ou abra no Visual Studio (`FontViewer.csproj`) e pressione F5.

## Gerar .exe (self-contained)

Para gerar um executável que não exige .NET instalado na máquina alvo:

- CLI (após instalar o .NET SDK):
  - `dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishTrimmed=false -p:EnableCompressionInSingleFile=true`
  - Saída: `bin/Release/net8.0-windows/win-x64/publish/FontViewer.exe`

- Visual Studio (Publish Profile incluso):
  - `Build > Publish` e selecione o perfil `WinX64-SelfContained`.
  - Saída: `bin/Publish/win-x64/FontViewer.exe`

## Empacotamento MSIX (guia resumido)

1. No Visual Studio, adicione um "Windows Application Packaging Project" ao solution.
2. Configure o projeto de pacote para referenciar o projeto WPF (dependência).
3. Defina propriedades de pacote: DisplayName, Publisher, Version e Capabilities conforme necessário.
4. Gere o pacote: `Project > Store > Create App Packages` (ou `Publish > Create App Packages`).
5. Assine o pacote (pode usar certificado de desenvolvimento) e distribua o `.msix`.

Referências úteis:
- https://learn.microsoft.com/windows/msix/packaging-tool/create-your-msix
- https://learn.microsoft.com/windows/apps/desktop/modernize/desktop-to-uwp-packaging-dotnet

## Estrutura do código

- `Models/` — modelos simples (`FontItem`, `NamedColor`).
- `ViewModels/` — MVVM base e `MainViewModel`.
- `Services/` — serviços utilitários (`FontService`, `PngExportService`).
- `Converters/` — conversores de UI para ícones, brushes e estilos.
- `App.xaml` — recursos globais e conversores.
- `MainWindow.xaml` — layout principal com painel lateral e pré-visualização.

## Observações de implementação

- Distinção entre fontes do sistema e do usuário com base no `GlyphTypeface.FontUri` (pasta `C:\Windows\Fonts` vs. `%LOCALAPPDATA%\Microsoft\Windows\Fonts`). Alguns casos podem não possuir caminho resolvível; o MVP faz best-effort.
- Exportação PNG renderiza o elemento de pré-visualização via `RenderTargetBitmap` e `PngBitmapEncoder` em 96 DPI.
- O app usa MVVM simples com `RelayCommand` e `INotifyPropertyChanged`.