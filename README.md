
<h1  align="center">G.E.C</h1>
<hr>

### Estrutura de Diretórios

> [!TIP]
> Essa estrutura não é concreta e pode ser modificada ao longo do desenvolvimento do projeto, use ela como um guia.
> Caso haja modificação, atualizar o modelo.

```
Assets/
├── Art/
│ ├── Cennary/                  # Cenários e elementos de fundo
│ ├── Characters/               # Personagens principais e suas variações
│ ├── Npcs/                     # Personagens não jogáveis (NPCs)
│ └── UI/                       # Elementos e ícones da interface de usuário
│
├── Fonts/                      # Arquivos de fontes e assets de texto
│
├── Resources/
│ ├── Prefabs/                 # Objetos reutilizáveis e instanciáveis
│       └── Menu               # Prefabs de cenas de menu
│       └── Gameplay           # Prefab de objetos de gameplay
│
├── StreamingAssets             # Mapas de nível de música usando .JSON
│
│ └── ScriptableObjects/        # Dados e configurações de jogo
│ └── Audio/                    # Sons para música e UI de jogo
│       └── Music               # Musicas de menu e jogo
│       └── UI                  # Sons de Ui, vozes e efeitos
│
├── Scripts/
│ ├── Classes/                  # Classes auxiliares e estruturas de dados
│ ├── Controllers/              # Controle de input, câmera e lógica principal
│ ├── Enums/                    # Definições de enums e tipos globais
│ ├── Gameplay/                 # Lógica central de gameplay
│ ├── Debugging/                # Testes e Debug
│ └── Managers/                 # Gerenciamento geral de estados e sistemas
```

## Descrição das Pastas

- **Art/**: Recursos visuais como modelos, fundos e elementos de interface.
- **Fonts/**: Arquivos de fontes e assets para renderização de texto.
- **Resources/**: Prefabs e ScriptableObjects para carregamento e configuração em tempo de execução.
- **Scenes/**: Arquivos de cenas do Unity para diferentes ambientes do jogo.
- **Scripts/**: Todos os scripts C#, organizados por gameplay, UI, gerenciamento e estruturas de dados.
- **Settings/**: Configurações do projeto, assets de renderização e templates.
- **TextMesh Pro/**: Assets e recursos para renderização avançada de texto.

### Coding Conventions

É recomendado que se utilize as normas de C# dadas pela Microsoft.
[Normas dadas pela Microsoft](https://learn.microsoft.com/pt-br/dotnet/csharp/fundamentals/coding-style/coding-conventions).

### Regras de Commit

Por favor aderir o máximo possivel.

> [!NOTE]
> Os commits devem seguir o padrão:
>
> ```
> tipo(especifico): descrição
> ```

Os tipos seguem a convenção dada em [ConventionalCommits](https://www.conventionalcommits.org/pt-br/v1.0.0/). Versão 1.0.0
