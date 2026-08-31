# Local AI with LM Studio (PT-BR)

This sample runs DBA Dash AI against a model hosted locally by LM Studio. Repository data sent to the model remains on the machine.

## Setup

1. Install LM Studio 0.4.1 or later.
2. Download a tool-capable instruct model appropriate for the machine. `Granite 4 Micro Q4_K_M` is a practical starting point for a computer with 16 GB RAM and a 4 GB GPU.
3. Start the local server on port `1234`.
4. Load the model using the stable identifier `dbadash-local`.
5. Copy `appsettings.local.example.json` to the DBA Dash AI deployment folder as `appsettings.local.json`.
6. Restart `DBADashAI` and then restart the DBA Dash GUI.

Example LM Studio CLI commands:

```powershell
lms server start --port 1234
lms load granite-4.0-micro --identifier dbadash-local --gpu max
```

Validate both services:

```powershell
Invoke-RestMethod http://localhost:1234/v1/models
Invoke-RestMethod http://localhost:5055/api/ai/health
Invoke-RestMethod http://localhost:5055/api/ai/diagnostics
```

The model list in the DBA Dash GUI should display `Granite 4 Micro (Local)`. Quick Start examples and model responses use Brazilian Portuguese when `AI:ResponseCulture` is `pt-BR`.

To translate the desktop AI Assistant buttons, labels and messages as well, set the following entry in `DBADash.exe.config` and restart the GUI:

```xml
<add key="AIInterfaceCulture" value="pt-BR" />
```

Change the value back to `en-US` to restore the English interface. Technical names and values are preserved in either language.

Local inference is normally slower than a cloud model. Reduce `Anthropic:MaxTokens`, `AI:MaxRowsPerResultSet`, and `AI:MaxPromptDataChars` for faster responses on modest hardware.
