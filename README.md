# DevOps na Prática - AppCalculos (Fase 1) 🚀

Este repositório contém a automação inicial do ciclo de vida da aplicação **AppCalculos**, uma biblioteca de regras de negócio em C# responsável por aplicar descontos condicionais em valores.

O foco desta fase é estabelecer a fundação técnica para a Integração Contínua (CI), Infraestrutura como Código (IaC) e Gerenciamento de Configuração, garantindo validações e provisionamentos automáticos antes de qualquer implantação.

## 🎯 Objetivos Alcançados

* Eliminação de processos manuais de teste e build.
* Garantia de qualidade do código através de testes unitários automatizados.
* Padronização e versionamento da infraestrutura em nuvem (preparando terreno para escalabilidade).
* Automação da configuração do servidor, transformando-o em um ambiente pronto para contêineres.
* Implementação de um portão de segurança que impede a integração de código defeituoso na branch principal.

## 🛠️ Tecnologias e Arquitetura

* **Linguagem:** C# (.NET 8.0)
* **Testes:** xUnit
* **CI/Pipeline:** GitHub Actions
* **IaC/Cloud:** Terraform & Amazon Web Services (AWS)
* **Gerenciamento de Configuração:** Ansible

---

## ⚙️ Integração Contínua (Pipeline)

O pipeline é acionado automaticamente a cada evento de `push`. O fluxo de execução garante feedback rápido através das seguintes etapas:

1. **Checkout:** Clonagem do código fonte.
2. **Setup:** Instalação do .NET SDK 8.0.
3. **Restauração:** Download de pacotes e dependências (`dotnet restore`).
4. **Build:** Compilação em modo Release (`dotnet build`).
5. **Testes:** Execução da suíte de testes unitários (`dotnet test`).

---

## ☁️ Infraestrutura como Código (IaC)

O ambiente inicial foi provisionado de forma declarativa utilizando Terraform, permitindo rastreabilidade e versionamento no Git.

**Especificações do Ambiente na AWS:**
* **Provedor:** AWS (Região `us-east-1`)
* **Recurso:** 1x Instância Amazon EC2
* **Dimensionamento:** `t3.micro`
* **Sistema Operacional:** Ubuntu Linux 22.04 LTS
* **Gerenciamento:** Arquivo `main.tf`

---

## 📦 Gerenciamento de Configuração (Ansible)

Após a criação da infraestrutura, o servidor é configurado de forma automatizada via Ansible para atuar como um Host Docker, preparando o terreno para a Fase 2 (Entrega Contínua).

* **Inventário (`hosts.ini`):** Mapeamento dinâmico do endereço IP público da instância EC2.
* **Playbook (`setup.yml`):** Script declarativo responsável por atualizar o SO, adicionar os repositórios oficiais e instalar o Docker Engine (`docker-ce`) de forma indempotente.

---

*Desenvolvido por Martin Brazon para a disciplina de DevOps na Prática.*
