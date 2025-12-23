# Superset PO Auditor

Aplicativo Windows Forms para auditar e corrigir traduções em arquivos GNU gettext `.po` do Apache Superset.

## Características

- ✅ Valida placeholders Python (`%(name)s`, `%(count)d`)
- ✅ Detecta repetições suspeitas
- ✅ Triagem opcional com LibreTranslate (cálculo de similaridade)
- ✅ Auditoria inteligente com LLM via OpenRouter
- ✅ Interface visual com grid de resultados e painel de detalhes
- ✅ Modo dry-run para revisar antes de salvar
- ✅ Preserva comentários e metadados do arquivo .po original

## Requisitos

- Windows 10 ou superior
- .NET 8 SDK ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- Conta OpenRouter com API Key ([Criar conta](https://openrouter.ai/))
- (Opcional) Instância LibreTranslate rodando localmente

## Instalação

### 1. Instalar dependências NuGet

```bash
dotnet restore
```

A biblioteca `Karambolo.PO` versão 1.12.0 será instalada automaticamente.

### 2. Compilar o projeto

```bash
dotnet build
```

### 3. Executar

```bash
dotnet run
```

Ou compile em Release e execute o `.exe`:

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

## Configuração

### OpenRouter API Key

1. Acesse [OpenRouter](https://openrouter.ai/)
2. Crie uma conta e obtenha sua API Key
3. Insira a API Key no campo "API Key" do aplicativo

### Modelo recomendado

- **Default**: `openai/gpt-4o-mini` (rápido e barato)
- **Alternativas**: `anthropic/claude-3-haiku`, `google/gemini-flash-1.5`

### LibreTranslate (Opcional)

Para triagem automática antes da LLM:

#### Opção 1: Docker

```bash
docker run -d -p 5000:5000 libretranslate/libretranslate
```

#### Opção 2: Python

```bash
pip install libretranslate
libretranslate --port 5000
```

Configure a URL no app: `http://localhost:5000`

## Uso

### Passo a passo

1. **Selecione o arquivo .po de entrada**
   - Clique em "Browse" ao lado de "Arquivo .po"
   - Escolha seu arquivo `pt_BR.po` ou similar

2. **Configure o arquivo de saída**
   - O app sugere automaticamente `[nome]_fixed.po`
   - Você pode alterar o caminho

3. **Configure a API Key e modelo**
   - Insira sua OpenRouter API Key
   - Modelo default: `openai/gpt-4o-mini`

4. **(Opcional) Configure LibreTranslate**
   - Marque "Usar LibreTranslate para triagem"
   - Insira URL (ex: `http://localhost:5000`)
   - Ajuste "Limite simil." (0.00 a 1.00, default 0.55)

5. **Execute a análise**
   - Clique em "Analisar"
   - Aguarde o processamento (log na parte inferior)
   - Resultados aparecem na grid

6. **Revise os resultados**
   - Selecione linhas na grid para ver detalhes
   - Marque/desmarque "Aplicar" por item
   - Coluna "Motivo" mostra por que a alteração foi sugerida

7. **Salve o arquivo**
   - Clique em "Salvar"
   - Apenas itens com "Aplicar" marcado serão alterados

### Modo Dry-Run

Marque "Dry-run" para analisar sem habilitar o botão Salvar. Útil para:
- Estimar quantidade de alterações
- Validar configurações
- Gerar relatório sem modificar arquivos

## Exemplo de Critérios

### Caso 1: Tradução incorreta

```
msgid: "Current year"
msgstr: "Executar consulta"
```

**Resultado**: `fix=true`, sugestão: `"Ano atual"`

### Caso 2: Tradução correta

```
msgid: "Running statement %(statement_num)s out of %(statement_count)s"
msgstr: "Executando instrução %(statement_num)s de %(statement_count)s"
```

**Resultado**: `fix=false`, nenhuma alteração

### Caso 3: Placeholder inválido

```
msgid: "Query %(id)s"
msgstr: "Consulta"
```

**Resultado**: `fix=true`, placeholder `%(id)s` faltando

### Caso 4: msgid curto (ignorado)

```
msgid: "Ok"
msgstr: "OK"
```

**Resultado**: Ignorado (length <= 3)

## Estrutura do Projeto

```
SupersetPoAuditor/
├── Models/
│   ├── TranslationEntry.cs
│   ├── LlmResponse.cs
│   ├── LibreTranslateRequest.cs
│   └── OpenRouterRequest.cs
├── Services/
│   ├── PoLoader.cs
│   ├── LibreTranslateClient.cs
│   ├── OpenRouterClient.cs
│   └── AuditEngine.cs
├── Utils/
│   ├── PlaceholderValidator.cs
│   └── SimilarityCalculator.cs
├── MainForm.cs
├── MainForm.Designer.cs
├── Program.cs
└── SupersetPoAuditor.csproj
```

## Troubleshooting

### Erro: "Erro ao carregar arquivo .po"

- Verifique se o arquivo é um `.po` válido
- Teste abrir com editor de texto (UTF-8)

### Erro: "HTTP 401 Unauthorized"

- Verifique se a API Key do OpenRouter está correta
- Confirme se há créditos na conta

### Erro: "HTTP 429 Too Many Requests"

- O app já implementa retries automáticos
- Aguarde alguns segundos e tente novamente

### LibreTranslate não conecta

- Verifique se o serviço está rodando: `curl http://localhost:5000`
- Teste a URL no navegador
- Desmarque "Usar LibreTranslate" para pular esta etapa

## Logs

Os logs aparecem no TextBox inferior da janela, incluindo:
- Timestamp de cada operação
- Progresso da análise
- Erros e avisos

## Performance

- **Concorrência**: 3 requisições simultâneas (configurável em `AuditEngine.cs`)
- **Rate limiting**: Implementado com `SemaphoreSlim`
- **Retries**: 2 tentativas automáticas em falhas HTTP

## Licença

Este projeto é fornecido "como está" para uso educacional e interno.

## Autor

Desenvolvido como ferramenta de auditoria para traduções do Apache Superset.

