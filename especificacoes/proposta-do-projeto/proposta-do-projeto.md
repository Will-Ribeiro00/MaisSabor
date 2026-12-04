# Proposta Técnica e Comercial

## Sistema de Gestão de Pedidos — Mais Sabor Marmitaria e Lanche

![Mais Sabor](../img/mais_sabor_logo.png)

| | |
|---|---|
| **Cliente** | Mais Sabor — Marmitaria e Lanche |
| **Responsável técnico** | Williansberg Ribeiro da Silva |
| **Tipo de solução** | Aplicação desktop para Windows (uso local) |
| **Documentos relacionados** | [Funcionalidades](funcionalidades.md) · [Regras de negócio](regras-de-negocio.md) · [Wireframe](../wireframe) · [Modelo lógico](../banco-de-dados/modelo-logico.png) |

---

## 1. Contexto

A Mais Sabor é uma marmitaria de pequeno porte que produz refeições diariamente e as entrega aos clientes em embalagens do tipo marmitex. O cardápio varia a cada dia, com base em uma lista recorrente de pratos que a empresa já prepara, e as marmitas são vendidas em dois tamanhos (P e M). A empresa também comercializa itens avulsos, como bebidas e sobremesas.

Os pedidos são recebidos pelo WhatsApp e atendidos pela própria proprietária, que concentra o atendimento, a produção e o controle das vendas.

## 2. Cenário atual

Hoje todo o controle da operação é feito manualmente:

- **Registro dos pedidos em comandas de papel**, preenchidas à mão a partir das mensagens recebidas.
- **Apuração manual das vendas do dia**: quantidade de marmitas P e M vendidas e valor total, calculados à mão.
- **Ausência de histórico consolidado**: não há uma forma prática de consultar vendas de dias ou meses anteriores.

### Impactos identificados

| Impacto | Consequência |
|---|---|
| Cálculos manuais | Risco de erro no total do pedido e no fechamento do dia |
| Comandas em papel | Risco de perda, rasura ou ilegibilidade das informações |
| Falta de histórico | Dificuldade para acompanhar o faturamento e identificar os itens mais vendidos |
| Retrabalho no fechamento | Tempo gasto ao fim do dia consolidando informações manualmente |

## 3. Objetivo

Substituir o controle manual por um sistema simples e confiável que permita:

- registrar, consultar, alterar e excluir pedidos de forma ágil;
- montar o cardápio do dia a partir de um catálogo de produtos;
- calcular automaticamente os valores dos pedidos e o resumo do dia;
- gerar relatórios de vendas em Excel para acompanhamento do negócio.

O sistema deve ser **mais prático que o papel e a caneta** para uma usuária com pouca familiaridade com tecnologia. Esse é o principal critério de sucesso do projeto.

## 4. Escopo da solução

| Módulo | Descrição |
|---|---|
| **Produtos** | Catálogo de produtos por categoria (proteínas, acompanhamentos, bebidas e sobremesas), com cadastro, edição, inativação e reativação. |
| **Configurações** | Preços das marmitas P e M, valor da proteína adicional e parâmetros de backup. |
| **Dia de trabalho** | Abertura e fechamento do dia de vendas, com resumo do dia e fechamento automático de dias que ficaram abertos. |
| **Cardápio do dia** | Seleção, a partir do catálogo, dos itens disponíveis para venda no dia. |
| **Pedidos** | Registro, consulta, alteração e exclusão de pedidos, com montagem das marmitas, itens avulsos, forma de pagamento e taxa de entrega. Os preços são registrados no momento da venda, preservando o histórico. |
| **Relatórios** | Exportação das vendas para Excel (.xlsx), com filtro por dia, por período de até 30 dias ou por mês. |
| **Backup** | Cópia automática dos dados ao fechar o dia, para uma pasta sincronizada com a nuvem (OneDrive ou Google Drive). |

O detalhamento de cada módulo e a ordem de desenvolvimento estão no documento [Funcionalidades](funcionalidades.md). As regras que o sistema deve seguir estão em [Regras de negócio](regras-de-negocio.md).

## 5. Diretrizes de usabilidade

Por se tratar de uma usuária não técnica, a interface segue estas diretrizes:

- **Poucas telas**, com uma tela inicial que dá acesso direto às ações do dia a dia.
- **Botões e textos grandes**, adequados a notebook e ao uso por toque.
- **Linguagem simples**, sem termos técnicos.
- **Confirmação antes de ações irreversíveis**, como excluir um pedido ou fechar o dia.
- **Mensagens que orientam o próximo passo**, em vez de apenas informar o erro.
- **Identidade visual da marca**, com as cores e a logo da Mais Sabor.

## 6. Proposta técnica

### 6.1 Arquitetura

A solução é organizada em camadas, com responsabilidades bem definidas:

| Camada | Responsabilidade |
|---|---|
| **Domain** | Entidades, regras de negócio e contratos de acesso a dados |
| **Application** | Casos de uso e validações |
| **Communication** | Objetos de entrada e saída dos casos de uso |
| **Exception** | Exceções e mensagens de erro padronizadas |
| **Infrastructure** | Acesso ao banco de dados, migrations, geração de planilhas e backup |
| **Wpf** | Interface gráfica, no padrão MVVM (Model-View-ViewModel) |

Os princípios de DDD (Domain-Driven Design) são aplicados de forma pragmática: as regras de negócio relevantes (dia de trabalho, pedidos e cálculo de valores) ficam concentradas no domínio, enquanto os cadastros simples seguem um modelo direto. A camada de apresentação não acessa o banco de dados nem implementa regras de negócio: ela apenas aciona os casos de uso.

### 6.2 Tecnologias

| Finalidade | Tecnologia |
|---|---|
| Plataforma | .NET 10 (versão LTS, com suporte de longo prazo) |
| Interface | WPF, com CommunityToolkit.Mvvm |
| Banco de dados | SQLite (embarcado na aplicação) |
| Acesso a dados | Entity Framework Core |
| Versionamento do banco | FluentMigrator |
| Validações | FluentValidation |
| Geração de planilhas | ClosedXML |
| Testes automatizados | xUnit, Shouldly, Moq e Bogus |
| Integração contínua e qualidade | GitHub Actions e SonarCloud |

### 6.3 Armazenamento local

A solução **não depende de servidor, internet ou serviços em nuvem** para funcionar. O banco de dados é um único arquivo armazenado no próprio computador da cliente. Essa escolha considera:

- **Custo**: não há despesas recorrentes com hospedagem, banco de dados ou licenças.
- **Disponibilidade**: o sistema funciona mesmo sem conexão com a internet.
- **Volume de dados**: em uma estimativa conservadora de 100 pedidos por dia, o crescimento é da ordem de 20 MB por ano, muito abaixo da capacidade do SQLite e de qualquer computador atual.
- **Simplicidade de manutenção**: atualizações do banco de dados são aplicadas automaticamente ao abrir uma nova versão do sistema, sem intervenção da usuária.

### 6.4 Segurança dos dados

O principal risco de uma solução local é a perda do computador ou do disco. Para mitigá-lo:

- o banco de dados é copiado automaticamente a cada fechamento do dia;
- a cópia é gravada em uma pasta sincronizada com a nuvem, garantindo uma versão fora do equipamento;
- são mantidas as cópias mais recentes (30 por padrão), permitindo recuperar os dados de dias anteriores.

### 6.5 Distribuição e requisitos

- **Distribuição**: arquivo executável único (.exe), sem necessidade de instalar o .NET ou outros componentes.
- **Sistema operacional**: Windows 10 ou 11, 64 bits.
- **Equipamento**: notebook com resolução mínima de 1366×768.

## 7. Análise de viabilidade

| Aspecto | Avaliação |
|---|---|
| **Técnica** | Viável. Todas as funcionalidades do escopo são atendidas por tecnologias consolidadas e sem custo de licenciamento. |
| **Financeira** | Sem custos recorrentes de infraestrutura, hospedagem ou licenças. |
| **Operacional** | Adequada ao perfil da usuária, com interface simplificada e validada por wireframe antes do desenvolvimento. |

### Riscos e mitigações

| Risco | Mitigação |
|---|---|
| Perda de dados por falha do computador | Backup automático diário em pasta sincronizada com a nuvem |
| Erro operacional (exclusão ou alteração indevida) | Confirmações antes de ações irreversíveis; produtos inativados, e não apagados |
| Divergência de valores em pedidos antigos após mudança de preço | Registro do nome e do preço dos itens no momento da venda |
| Dificuldade de adaptação da usuária | Interface simplificada, linguagem simples e fluxo semelhante ao da comanda em papel |
| Atualizações de versão | Migrations aplicadas automaticamente na inicialização |

## 8. Fora do escopo e evoluções futuras

Os itens abaixo não fazem parte desta entrega, mas a arquitetura foi pensada para permitir sua inclusão futura:

- **Impressão da comanda em impressora térmica (PDV)**, via protocolo ESC/POS, para uso na produção e para identificar a embalagem do pedido. Pode ser implementada de forma independente, mantendo a solução local.
- **Atendimento automatizado pelo WhatsApp**, com consulta do cardápio do dia, validação do horário de atendimento e registro do pedido pelo próprio cliente. Exige a API oficial do WhatsApp Business, um servidor acessível pela internet e um banco de dados compartilhado, o que gera custos recorrentes. A viabilidade será reavaliada conforme a evolução do negócio.

## 9. Entregáveis

- Aplicação desktop (.exe) instalada e configurada no computador da cliente.
- Catálogo de produtos e preços cadastrados com os dados reais da operação.
- Backup automático configurado em pasta sincronizada com a nuvem.
- Código-fonte versionado no GitHub, com testes automatizados e análise de qualidade contínua.
- Documentação: proposta do projeto, funcionalidades, regras de negócio, wireframe e modelo de dados.

## 10. Etapas do projeto

| Etapa | Descrição | Status |
|---|---|---|
| 1. Levantamento | Entendimento da operação, definição do escopo e das regras de negócio | Concluída |
| 2. Prototipação | Wireframe das telas e validação da experiência de uso | Concluída |
| 3. Modelagem | Modelo lógico do banco de dados | Concluída |
| 4. Base técnica | Estrutura da solução, entidades, banco de dados e migrations | Concluída |
| 5. Desenvolvimento | Implementação das funcionalidades, na ordem definida em [Funcionalidades](funcionalidades.md) | Em andamento |
| 6. Homologação | Testes de uso com a cliente e ajustes | Pendente |
| 7. Implantação | Instalação, carga dos dados reais e configuração do backup | Pendente |
