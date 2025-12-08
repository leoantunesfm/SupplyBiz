# SupplyBiz — Plataforma B2B de Cotações Unificada

SupplyBiz é uma plataforma digital que centraliza e otimiza o ciclo completo de cotações B2B, permitindo que empresas atuem tanto como Compradoras quanto como Fornecedoras em um ambiente flexível que suporta operações privadas (com fornecedores homologados) e públicas (mercado aberto). Este README descreve o propósito da aplicação, o domínio e os principais processos, incluindo integrações essenciais de identidade/acesso e notificações.

---

## Visão Geral

Em muitas empresas, o processo de compras demanda tempo e recursos: localizar fornecedores, solicitar cotações, comparar propostas e selecionar vencedores. Além disso, as organizações precisam operar em dois cenários distintos:
- Ambiente controlado com fornecedores homologados (cotações privadas).
- Mercado aberto para descobrir novos parceiros e obter preços mais competitivos (cotações públicas).

SupplyBiz resolve esse problema com um domínio de cotações unificado, no qual a entidade central “Empresa” pode assumir múltiplos papéis — Compradora e Fornecedora — sem a separação rígida entre “cliente” e “fornecedor”. O resultado é uma experiência fluida, audível e escalável para todo o ciclo de vida de uma cotação.

---

## Propósito Principal (Detalhado)

O propósito da SupplyBiz é oferecer uma plataforma única, segura e extensível para:
- Orquestrar o ciclo completo de cotações B2B, da criação à seleção da proposta vencedora.
- Permitir que uma mesma Empresa atue simultaneamente como Compradora e Fornecedora, conforme seu contexto de negócio.
- Operar com visibilidade privada (restrita a fornecedores homologados) ou pública (para toda a base da plataforma), maximizando eficiência e competitividade.
- Sustentar governança e compliance, com trilhas de auditoria, segregação de funções e regras de autorização robustas.
- Integrar-se com serviços externos para identidade/acesso (IAM) e notificações ativas (WhatsApp), garantindo segurança e alto engajamento.

Em termos práticos, SupplyBiz:
- Melhora o tempo de resposta e a qualidade das propostas recebidas;
- Aumenta a concorrência saudável quando desejado (cotações públicas);
- Mantém controle e compliance em ambientes privados com fornecedores homologados;
- Automatiza comunicações-chave ao longo das jornadas de Compradoras e Fornecedoras, reduzindo fricção operacional.

---

## Atores e Papéis

- Empresa (entidade principal):
  - Compradora: cria e publica Cotações para aquisição de produtos/serviços.
  - Fornecedora: responde a Cotações com Propostas comerciais.
- Usuário (pessoa física vinculada a uma Empresa):
  - Possui permissões baseadas em função (ex.: Comprador, Gestor de Contratos, Financeiro), determinando as ações disponíveis.
  - Vincula-se à Empresa e autentica-se via provedor de identidade externo (ver IAM).

---

## Processos Essenciais

### Jornada da Empresa Compradora
1. Gerenciamento de Fornecedores
   - Cadastra e mantém lista de fornecedores preferenciais para cotações privadas.
2. Criação da Cotação
   - Define itens, especificações técnicas, quantidades, prazos e critérios.
3. Publicação da Cotação
   - Privada: enviada somente aos fornecedores selecionados.
   - Pública: visível a toda a base da plataforma que atende critérios de segmentação.
4. Análise e Seleção
   - Recebe Propostas, compara ofertas e seleciona a vencedora.
   - Gera trilha de auditoria e relatórios.

### Jornada da Empresa Fornecedora
1. Cadastro e Perfil
   - Acesso por inscrição espontânea ou convite.
   - Configura perfil de fornecimento (dados, certificações, SLAs, etc.).
2. Segmentação
   - Define áreas de atuação (ex.: “material de escritório”, “serviços de TI”).
   - Configura regiões geográficas de entrega.
   - Recebe apenas notificações relevantes conforme segmentação.
3. Resposta à Cotação
   - Ao receber notificação (pública ou privada), elabora e envia Proposta comercial.
4. Acompanhamento
   - É notificada sobre o resultado (sucesso ou não) e pode analisar feedback.

---

## Integrações e Serviços Externos

### 1) Plataforma de Identidade e Acesso (IAM)
- Autenticação Delegada:
  - Login do Usuário delegado a provedor externo (Azure AD, Okta, OpenID Connect).
- Autorização no Domínio:
  - A plataforma mantém controle das permissões (o que o Usuário pode fazer).
- Impactos:
  - Usuário possui um ID de referência (ex.: `subjectId`) oriundo do IdP.
  - Vínculo Usuário-Empresa e atribuição de papéis/funções é responsabilidade central do domínio.

### 2) Serviço de Notificações via WhatsApp
- Integração com API WhatsApp Business para notificações ativas:
  - Fornecedora:
    - Convite para Cotação Privada.
    - Alerta quando Cotação Pública corresponder à sua Segmentação.
    - Notificação de resultado da cotação.
  - Compradora:
    - Notificações sobre novas Propostas recebidas.
    - Alertas de prazos e cotações prestes a expirar.

---

## Arquitetura de Domínio e Contextos

A plataforma é organizada em contextos de domínio (bounded contexts) que se relacionam por contratos explícitos, kernels compartilhados e políticas de ACL (Access Control List).

- Contexto de Cotações (Básico)
  - Núcleo do domínio: criação, publicação, recepção de propostas e seleção.
- Contexto de Empresas (Suporte)
  - Cadastro e relacionamento entre Empresas (papéis, homologações).
- Contexto de Usuários (Suporte)
  - Perfil, funções e permissões, vinculação ao `subjectId` do IAM.
- Contexto de Cadastros (Suporte)
  - Catálogos, itens, categorias e dados mestres compartilhados.
- Contexto de Identidade e Acesso (Genérico)
  - Integração IAM (OpenID Connect, SCIM/Provisioning, etc.).
- Contexto de Notificações (Genérico)
  - Orquestração de canais e templates para WhatsApp e futuros canais.

Diagramas anexos:
- Diagrama 1 — Mapa de Contextos do Domínio
  - Representa a visão macro dos contextos e suas relações.
- Diagrama 2 — Relações entre Contextos e padrões (Shared Kernel, ACL, Upstream/Downstream)
  - Detalha dependências, direções e contratos.

> Observação: Os diagramas estão anexados a este repositório e devem ser referenciados nas especificações técnicas e na documentação de arquitetura. Recomenda-se mantê-los atualizados conforme evolução do domínio.

---

## Principais Benefícios

- Eficiência: reduz o tempo entre a criação da cotação e a seleção da proposta.
- Flexibilidade: operação privada (controle) ou pública (competitividade) com a mesma base de processos.
- Governança e Compliance: trilhas de auditoria, segregação de funções e contratos entre contextos.
- Segurança: autenticação delegada e autorização centralizada no domínio.
- Engajamento: notificações ativas por WhatsApp elevam a responsividade dos atores.
- Escalabilidade: arquitetura por contextos favorece evolução independente e integrações futuras.

---

## Casos de Uso Exemplares

- Compradora publica cotação privada para fornecedores homologados de “serviços de TI” com prazo de 7 dias.
- Fornecedora configurada para “material de escritório” recebe notificação de cotação pública relevante e envia proposta.
- Compradora recebe alertas de novas propostas e de cotação próxima da expiração, facilita a tomada de decisão.
- Usuário autenticado via Azure AD acessa SupplyBiz e, com função “Comprador”, cria cotação de itens padronizados do catálogo.

---

## Fluxos de Dados (alto nível)

- Autenticação:
  - Usuário → IAM (OpenID Connect) → SupplyBiz recebe `subjectId` e tokens.
- Autorização:
  - SupplyBiz avalia funções e permissões do Usuário no contexto da Empresa.
- Cotações:
  - Compradora cria → define visibilidade (privada/pública) → Fornecedoras recebem notificações → enviam Propostas → Compradora analisa e seleciona.
- Notificações (WhatsApp):
  - Eventos de cotação disparam mensagens conforme regras e segmentação.
- Cadastros:
  - Itens, categorias e dados mestres mantidos no Contexto de Cadastros com kernels compartilhados conforme necessário.

---

## Segurança e Compliance

- Dados sensíveis: tratados com princípios de minimização e criptografia em trânsito e, quando aplicável, em repouso.
- Segregação de funções: funções de Usuário determinam capacidades operacionais (ex.: criação de cotação vs. aprovação).
- Auditoria: eventos críticos (criação/publicação/seleção) são registrados com carimbo de tempo e ator responsável.
- Integração IAM: autenticação delegada; tokens verificados e renovados conforme políticas do provedor.

---

## Roadmap Inicial

1. MVP de Cotações:
   - Criação, publicação (privada/pública), recepção de Propostas, seleção.
2. Integração IAM (OpenID Connect):
   - Login, perfil vinculado a `subjectId`, mapeamento de funções.
3. Notificações WhatsApp:
   - Eventos-chave das jornadas de Compradora e Fornecedora.
4. Cadastros e Catálogos:
   - Itens, categorias e dados mestres, com kernels compartilhados.
5. Relatórios e Auditoria:
   - Painéis de análise e trilhas de auditoria exportáveis.

---

## Glossário

- Empresa: entidade organizacional que pode atuar como Compradora e/ou Fornecedora.
- Usuário: pessoa física vinculada a uma Empresa, com funções e permissões.
- Cotação: solicitação formal de propostas comerciais para produtos/serviços.
- Proposta: resposta comercial enviada por uma Fornecedora a uma Cotação.
- Segmentação: classificação por área de atuação e região de entrega de uma Fornecedora.
- IAM: Identity and Access Management; provê autenticação delegada e gestão de identidade.
- Shared Kernel: subconjunto de modelo/dados compartilhado entre contextos com forte contrato.
- ACL: Access Control List; política/estrutura para autorização e controle de acesso.
- Upstream/Downstream: direção de dependência/fluxo entre contextos em integração.

---

## Referências dos Diagramas

- Diagrama de Mapa de Domínio e Contextos (Anexo)
- Diagrama de Relações entre Contextos (Shared Kernel, ACL, Upstream/Downstream) (Anexo)

---

## Contato e Contribuição

- Sugestões e melhorias são bem-vindas.
- Contribuições devem seguir as políticas de autorização e revisar impactos nos contextos afetados.
- Consulte as diretrizes internas para nomenclatura, testes e qualidade de código.
