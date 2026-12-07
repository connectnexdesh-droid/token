# Token Extractor

A lightweight Windows desktop app that extracts values for user-configured key names from pasted text.

## Custom keys

The app starts with these example keys:

- labib_token
- oathh_token
- rad_token

Replace them with your own key names in the Custom Keys field. Separate keys with commas, spaces, or new lines, then click **Save keys**. The list is also saved locally when the app closes and loaded again at the next launch.

## Extraction behavior

- Finds every occurrence of any configured key, regardless of letter case.
- Matches complete key names, not a substring inside a longer name.
- Extracts only the value after the matching key and equals sign.
- Stops at the first semicolon (;). A line break is used as a fallback if a semicolon is missing.
- Ignores all surrounding/random text.
- Shows each extracted value on its own line.
- Keeps duplicates and preserves their original order.
- Updates the result automatically as you type or paste.
- Includes Copy All, Save as TXT, and Clear Input actions.
- Processes everything locally. It does not send text or extracted values to a server.

## Example

Configured keys:

~~~text
labib_token, oathh_token, rad_token
~~~

Input:

~~~text
kjfsdh random text labib_token=ABC123XYZ789; extra random text
oathh_token=KJDHSKJDH789; more text rad_token=XYZZ987654321;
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

~~~powershell
dotnet run
~~~

## Build

~~~powershell
dotnet build --configuration Release
~~~

## Publish for Windows x64

~~~powershell
dotnet publish TokenExtractor.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true --output .\publish
~~~

## Privacy note

Pasted text is processed in memory on your computer. The app does not make network requests or save input text automatically. Only the custom key-name list is saved locally in your Windows AppData folder. Extracted values are copied or exported only when you choose those actions. Treat extracted values as sensitive credentials.
