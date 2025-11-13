📘 Gestão de Equipamentos – Sistema de Inventário e Chamados

Sistema desenvolvido para automatizar o controle de equipamentos e chamados de manutenção utilizados por Junior em sua empresa.
O projeto segue uma arquitetura organizada com separação em camadas, garantindo fácil manutenção, clareza e escalabilidade.

📌 Funcionalidades Principais
✅ 1. Gestão de Equipamentos

Permite registrar, listar, editar e excluir equipamentos do inventário.

Cada equipamento contém:

Identificador único (ID)

Nome (mínimo 6 caracteres)

Preço de aquisição

Número de série

Data de fabricação

Fabricante

Operações disponíveis:

✔ Cadastro de novos equipamentos

✔ Visualização de todos os equipamentos

✔ Edição completa dos dados

✔ Exclusão de equipamentos

✅ 2. Gestão de Chamados de Manutenção

Permite registrar e acompanhar chamados vinculados a equipamentos.

Cada chamado contém:

Identificador único (ID)

Título

Descrição

Equipamento vinculado

Data de abertura

Número de dias aberto (calculado automaticamente)

Operações disponíveis:

✔ Registro de chamados

✔ Visualização de chamados com dias em aberto

✔ Edição de chamados

✔ Exclusão de chamados

🧩 Arquitetura do Projeto

O sistema foi estruturado em camadas bem definidas:

/Equipamentos
    Equipamento.cs

/Chamados
    Chamado.cs

/Repositories
    EquipamentoRepository.cs
    ChamadoRepository.cs

/Services
    EquipamentoService.cs
    ChamadoService.cs

/Menu
    MenuPrincipal.cs

/Utils
    Validador.cs

Program.cs

✔ Entities

Classes que representam os objetos principais do sistema.

✔ Repositories

Responsáveis pelo armazenamento e manipulação dos dados em memória.

✔ Services

Contêm a lógica de negócio com validações e regras do sistema.

✔ Menu

Interface de navegação em console, organizada em menus e submenus.

✔ Utils

Ferramentas auxiliares para validação de dados.

🚀 Como Executar o Projeto

Clone o repositório:

git clone <url-do-repositorio>


Abra o projeto em sua IDE (Visual Studio, VS Code, Rider, etc.)

Compile e execute:

dotnet run


Navegue pelo menu exibido no console.

🧪 Validações Implementadas

Nome do equipamento com mínimo de 6 caracteres

Preço válido (decimal)

Data válida

Equipamento obrigatório para chamados

Seleção por ID com verificação de existência

📄 Requisitos Atendidos

✔ 100% dos requisitos de Equipamentos

✔ 100% dos requisitos de Chamados

✔ Código modular e organizado

✔ Saída amigável e formatação clara

✔ Menu intuitivo com separação lógica

👨‍💻 Tecnologias Utilizadas

C# .NET

Programação orientada a objetos

Estrutura modular com múltiplas pastas

Entrada e saída por console

📌 Possíveis Extensões Futuras

Persistência de dados (arquivos ou banco de dados)

Interface gráfica (WinForms, WPF ou Web)

Relatórios de chamados e equipamentos

Autenticação de usuários

🏆 Autor

Projeto desenvolvido como parte do treinamento da Academia do Programador.
