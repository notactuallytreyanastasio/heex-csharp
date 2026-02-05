# heex-csharp

HEEx template parser for C#/.NET. Parse Phoenix LiveView templates in .NET applications.

## Installation

Download from [GitHub Releases](https://github.com/notactuallytreyanastasio/heex-csharp/releases):

```bash
# Download the latest release
curl -LO https://github.com/notactuallytreyanastasio/heex-csharp/releases/latest/download/Heex.dll
```

Add the DLL as a reference in your project.

## Usage

```csharp
using Heex;

// Parse a HEEx template
var doc = HeexGlobal.Parse(@"
    <div class={@class}>
      <.button variant=""primary"">
        Click me
      </.button>
    </div>
");

// Render back to HTML
Console.WriteLine(HeexGlobal.RenderHtml(doc));

// Get JSON AST for tooling
Console.WriteLine(HeexGlobal.RenderJson(doc));

// Debug tree view
Console.WriteLine(HeexGlobal.RenderDebug(doc));
```

## API

### `HeexGlobal.Parse(string template): Document`

Parses a HEEx template string and returns an AST.

### `HeexGlobal.RenderHtml(Document doc): string`

Renders the AST back to an HTML string.

### `HeexGlobal.RenderJson(Document doc): string`

Renders the AST as a JSON string (useful for tooling).

### `HeexGlobal.RenderDebug(Document doc): string`

Renders a debug tree view of the AST.

## Supported Syntax

- HTML elements and attributes
- Self-closing elements (`<br />`, `<input>`)
- Phoenix components (`.button`, `MyApp.Button`)
- Slots (`:header`, `:footer`)
- Expressions (`{@value}`, `{@user.name}`)
- Dynamic attributes (`class={@class}`)
- Spread attributes (`{@rest}`)
- Special attributes (`:if`, `:for`, `:let`)
- EEx tags (`<%= %>`, `<% %>`, `<%# %>`)
- HTML comments (`<!-- -->`)

## Requirements

- .NET 6.0+

## Source

Generated from [httpeex](https://github.com/notactuallytreyanastasio/httpeex) using [Temper](https://temperlang.dev).

## License

MIT
