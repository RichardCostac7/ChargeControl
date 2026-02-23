# ChargeControl API
API REST desenvolvida em .NET 8 + ASP.NET Core Web API + Entity Framework Core + PostgreSQL, com foco em organização de camadas, clareza nas regras de negócio e padronização de respostas.

Tecnologias Utilizadas:
.NET 8
ASP.NET Core Web API
Entity Framework Core
PostgreSQL (Npgsql)
Swagger / OpenAPI

Estrutura da Solução:
A aplicação foi organizada em camadas com separação clara de responsabilidades:

🔹 ChargeControl.Api

Controllers
DTOs (ViewModels)
Mapeamentos (Mappers)
Contrato padrão de erro
Configuração do Swagger

🔹 ChargeControl.Core

Entidades de domínio
Enums (Status, PaymentMethod)
Regras centrais do sistema

🔹 ChargeControl.Infrastructure

DbContext
Mapeamentos do EF Core
Migrations

Como Executar o Projeto
1️⃣ Pré-requisitos
PostgreSQL instalado e rodando na porta 5432

2️⃣ Criar banco de dados
Criar um banco chamado: charge_control

Configurar string de conexão
Arquivo:
ChargeControl.Api/appsettings.json

Exemplo: 
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=charge_control;Username=postgres;Password=YOUR_PASSWORD"
  }
}

Executar as migrations (Visual Studio):
Tools → NuGet Package Manager → Package Manager Console
Projeto padrão: ChargeControl.Infrastructure

Executar:
Add-Migration InitialCreate -Project ChargeControl.Infrastructure -StartupProject ChargeControl.Api
Update-Database -Project ChargeControl.Infrastructure -StartupProject ChargeControl.Api


Executar a API:

Pressione F5 no Visual Studio -> Acesse o Swagger:https://localhost:{porta}/swagger

Endpoints Implementados:

👤 Responsáveis
POST /api/responsibles
GET /api/responsibles
GET /api/responsibles/{id}

🏢 Centros de Custo
POST /api/cost-centers
GET /api/cost-centers
GET /api/cost-centers/{id}
DELETE /api/cost-centers/{id}

💰 Planos de Pagamento
POST /api/payment-plans
GET /api/payment-plans
GET /api/payment-plans/{id}

📌 Regra de Negócio:
O campo TotalAmount deve ser exatamente igual à soma dos valores das cobranças (Charges.Amount).
Se não bater, retorna erro de validação.

📌 Exemplo de criação de plano com duas cobranças
{
  "responsibleId": 1,
  "costCenterId": 2,
  "totalAmount": 1200,
  "charges": [
    { "amount": 500, "dueDate": "2026-02-22", "paymentMethod": 1 },
    { "amount": 700, "dueDate": "2026-02-23", "paymentMethod": 2 }
  ]
}

🧾 Cobranças
🔹 Cancelar cobrança:
POST /api/charges/{id}/cancel

Regras:
Não é permitido cancelar cobrança que esteja PAGA.
Não é permitido cancelar cobrança já CANCELADA.

🔹 Registrar pagamento:
POST /api/charges/{id}/payments

Regras:
Não é permitido pagar cobrança CANCELADA.
Não é permitido pagar cobrança já PAGA.
Pagamentos parciais são permitidos.
Quando o valor total pago atingir o valor da cobrança, o status é alterado para PAID.

📌 Exemplo de pagamento parcial
{
  "amount": 200
}

Resposta:

{
  "message": "Partial payment registered for chargeId=4. remainingAmount=500.",
  "chargeId": 4,
  "chargeAmount": 700,
  "paidTotalAmount": 200,
  "remainingAmount": 500,
  "status": "ISSUED"
}

📌 Status das Cobranças
Persistidos no banco:

ISSUED
PAID
CANCELLED

Status derivado:
OVERDUE (quando DueDate < data atual e status ainda ISSUED)

📦 Padrão de Erro:
Todos os erros retornam JSON padronizado:

{
  "message": "TotalAmount must match the sum of Charges.Amount.",
  "code": "VALIDATION_ERROR",
  "details": {
    "totalAmount": 1000,
    "chargesSum": 1200
  }
}
📌 Decisões Técnicas
Separação entre Entity (Domínio) e DTO (Contrato da API).
Validações de regra de negócio realizadas antes da persistência.
Uso de AsNoTracking() para otimização em consultas.
Uso de DateOnly para representar datas de vencimento.
Código de cobrança gerado automaticamente no momento da criação.
Tratamento explícito de regras de cancelamento e pagamento.

📎 Observações Finais

O projeto foi desenvolvido com foco em:
Clareza das regras de negócio
Organização de camadas
Padronização de respostas
Legibilidade de código
Estrutura pronta para evolução futura
