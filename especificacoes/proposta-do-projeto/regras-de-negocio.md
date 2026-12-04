# Mais Sabor — Regras de negócio

Sistema desktop (WPF) para a marmitaria Mais Sabor registrar pedidos, montar o cardápio do dia e gerar relatórios de venda.
Uso local, em um notebook Windows, sem servidor e sem custo de infraestrutura.

## Dia de trabalho

- Só é possível criar ou alterar pedidos com um dia de trabalho **aberto**.
- Só existe um dia aberto por vez, e cada dia corresponde a uma única data do calendário.
- O dia é fechado manualmente pelo botão "Fechar o dia" (com confirmação e resumo do dia).
- Se o dia ficar aberto de uma data para outra, ele é **fechado automaticamente** na próxima vez que o sistema abrir, com um aviso.
- Ao fechar o sistema (botão "X") com o dia aberto, o sistema oferece 3 opções:
  1. Voltar para o sistema;
  2. Só fechar o sistema (o dia continua aberto);
  3. Encerrar o dia e sair.
- Ao fechar o dia, é feito o backup automático do banco.

## Catálogo de produtos

- Produtos pré-cadastrados: cadastrar, listar, editar, inativar e reativar.
- Categorias: **Proteínas**, **Acompanhamentos**, **Bebidas** e **Sobremesas**.
- **Nome**: obrigatório, até 100 caracteres, sem espaços nas pontas.
- **Nome único** no catálogo inteiro (ativos e inativos), sem diferenciar maiúsculas de minúsculas. Se já existir um produto inativo com o mesmo nome, a mensagem orienta a reativá-lo.
- **Preço**:
  - Bebidas e sobremesas: obrigatório e maior que zero.
  - Proteínas e acompanhamentos: não têm preço próprio (o valor vem do tamanho da marmita). A tela bloqueia o campo; se mesmo assim vier um preço, o sistema descarta.
- **Edição**: todos os campos podem ser alterados, inclusive nome e categoria, respeitando as regras acima. Pedidos antigos não mudam, porque guardam o snapshot.
- **Excluir = inativar** (exclusão lógica). O produto inativo some do catálogo e do cardápio, e pode ser reativado.
- **Não é possível inativar um produto que está no cardápio do dia aberto.** O sistema mostra um aviso explicando que é preciso primeiro removê-lo do cardápio de hoje.
- Listagem com filtro Ativos (padrão) / Inativos e filtro por categoria.

## Cardápio do dia

- É uma seleção dos produtos do catálogo, feita ao abrir o dia e editável enquanto o dia estiver aberto.
- Só os itens marcados no cardápio do dia aparecem na tela de pedido.

## Preços (configurações)

- Marmita **P** e marmita **M** têm preço fixo, configurável.
- A marmita inclui **1 proteína**. Cada proteína extra soma um valor configurável.
- Acompanhamentos: o cliente escolhe quantos quiser, sem custo.
- Mudar um preço vale só para os próximos pedidos.

## Pedido

- Campo obrigatório: **nome do cliente**.
- Campos opcionais: telefone, endereço, observação e taxa de entrega. Na comanda, campo vazio aparece como "Não informado".
- Forma de pagamento: Pix (padrão), Dinheiro ou Cartão. **Não existe venda fiado.**
- Taxa de entrega: vazia por padrão, preenchida manualmente quando houver.
- Um pedido pode ter várias marmitas e vários itens avulsos (bebidas e sobremesas).
- **Snapshot:** cada item do pedido guarda o nome e o preço do momento da venda.
- O pedido não tem status: ele apenas existe.
- Excluir um pedido sempre pede confirmação.

## Pedidos de dias anteriores

- A tela de pedidos tem um filtro de data, que abre em "Hoje".
- Pedidos de um dia já fechado ficam só para consulta. Ao tentar editar, o sistema avisa que o relatório daquele dia vai mudar e pede confirmação.

## Relatório (.xlsx)

- Filtros: dia atual, período (no máximo 30 dias) ou mês inteiro.
- O período é validado antes de gerar.
- A planilha tem 3 abas: Resumo do período, Pedidos e Itens vendidos.

## Backup

- O banco (SQLite) é copiado para uma pasta sincronizada (OneDrive ou Google Drive) ao fechar o dia.
- São mantidas as 30 cópias mais recentes.
- A cópia é feita pela função de backup do SQLite, para ficar consistente mesmo com o sistema aberto.

## Fora do escopo atual (perspectivas futuras)

- Impressão da comanda em impressora térmica (ESC/POS).
- Atendimento automático pelo WhatsApp.
