# Mais Sabor — Funcionalidades e ordem de desenvolvimento

Cada funcionalidade é feita de ponta a ponta, sempre na mesma ordem:

1. **Repositório**: interface no Domain e implementação na Infrastructure.
2. **Casos de uso**: requests e responses (Communication), mensagens de erro (Exception), validação (FluentValidation) e casos de uso (Application).
3. **Testes**: validadores e casos de uso.
4. **Tela**: ViewModel e View (MVVM) no projeto Wpf.

Antes de começar cada funcionalidade, o escopo e as regras são discutidos.

## Base (concluída)

- [x] Solução e projetos
- [x] Entidades do domínio
- [x] DbContext e mapeamentos (EF Core + SQLite)
- [x] Migrations (FluentMigrator) e seed
- [x] Injeção de dependência e migrations ao abrir o sistema

## Funcionalidades

| # | Funcionalidade | Telas (wireframe) | Depende de |
|---|---|---|---|
| 1 | **Produtos (catálogo)** | 06 | — |
| 2 | **Configurações** | 07 | — |
| 3 | **Dia de trabalho** | 01, 02, 09 | — |
| 4 | **Cardápio do dia** | 03 | 1, 3 |
| 5 | **Pedidos** | 04, 05, 09 | 1, 2, 3, 4 |
| 6 | **Relatório em Excel** | 08 | 5 |
| 7 | **Backup automático** | 07 | 2, 3 |
| 8 | **Publicação e instalação** | — | todas |

### 1. Produtos (catálogo)
- Cadastrar, listar, editar, inativar e reativar produtos.
- Filtros: Ativos (padrão) / Inativos e por categoria.
- **Inclui a base do WPF**, por ser a primeira tela: MVVM, navegação entre telas e estilos tirados do wireframe.

### 2. Configurações
- Preços da marmita P, da marmita M e da proteína extra.
- Pasta de backup e quantidade de cópias guardadas.

### 3. Dia de trabalho
- Abrir e fechar o dia, com o resumo do dia na confirmação.
- Fechamento automático do dia que ficou aberto de uma data para outra.
- Diálogo do "X" com o dia aberto (3 opções).
- Tela de Início nos dois estados: dia fechado e dia aberto (com o resumo do dia).

### 4. Cardápio do dia
- Marcar e desmarcar os produtos ativos que estão à venda hoje.
- Só é possível com o dia aberto.

### 5. Pedidos
- Criar, editar e excluir pedidos.
- Numeração diária, snapshot de nomes e preços e cálculo dos totais.
- Lista de pedidos com filtro de data (abre em "Hoje").
- Aviso ao editar pedido de dia já fechado.

### 6. Relatório em Excel
- Filtros: hoje, período (máximo de 30 dias) ou mês inteiro.
- Prévia dos números e planilha com 3 abas: Resumo do período, Pedidos e Itens vendidos.

### 7. Backup automático
- Cópia do banco ao fechar o dia, para a pasta configurada.
- Mantém as cópias mais recentes, conforme a configuração.

### 8. Publicação e instalação
- `.exe` único (self-contained) em Release.
- Seed com os produtos e preços reais da marmitaria.
- Instalação e teste no notebook da cliente.
- README com prints das telas.

## Perspectivas futuras (fora do escopo atual)

- Impressão da comanda em impressora térmica (ESC/POS).
- Atendimento automático pelo WhatsApp.
