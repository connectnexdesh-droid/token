# Token Extractor

A lightweight Windows desktop app that scans pasted text and extracts every value assigned to token=.

## What it does

- Finds every token= occurrence, regardless of letter case (token=, TOKEN=, etc.).
- Extracts only the value after token=.
- Stops a value at the first semicolon (;). A line break is used as a fallback if the semicolon is missing.
- Ignores all surrounding/random text.
- Shows each extracted token on its own line.
- Keeps duplicate tokens and preserves their original order.
- Updates the result automatically as you type or paste.
- Includes Copy All, Save as TXT, and Clear actions.
- Processes everything locally. It does not send text or tokens to a server.

## Example

Input:

~~~text
kjfsdhkjsdjfsjksdhfd random text
token=ABC123XYZ789;more random text
token=KJDHSKJDH789;
token=XYZZ987654321;
~~~

Output:

~~~text
ABC123XYZ789
KJDHSKJDH789
XYZZ987654321
~~~

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK (for development/building)

## Run from source

From the repository folder:

~~~powershell
dotnet run
~~~

## Build

~~~powershell
dotnet build --configuration Release
~~~

## Publish for Windows x64

This creates a self-contained Windows publish folder:

~~~powershell
dotnet publish TokenExtractor.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --output .\publish
~~~

The published application will be in the publish folder.

## Privacy note

The app processes pasted text in memory on your computer. It does not make network requests or save input automatically. If you use Copy All or Save as TXT, the extracted values are copied or saved only when you choose those actions. Treat tokens as sensitive credentials.
