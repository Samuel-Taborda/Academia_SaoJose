## 📥 Dowload

**[Clique aqui para baixar a v1.0.0 na aba de Releases](https://github.com/Samuel-Taborda/Academia_SaoJose/releases/tag/v1.0.0)**

## ✨ Principais Funcionalidades

* **Gestão de Alunos e Matrículas:** Cadastro completo, controle de status (ativo, inativo, trancado) e histórico de vinculação.
* **Controle de Turmas:** Banco de dados das turmas relacionado diretamente com os alunos, professores e horários.
* **Impressão de PDF:** Integração de fotos dos alunos no cadastro e geração/impressão automática de carteirinhas de identificação.
* **Gestão de Funcionários e Instrutores:** Controle de acesso ao sistema e vínculo de profissionais às turmas e alunos.

---

## 🗄️ Arquitetura e Banco de Dados

O grande diferencial desta aplicação é o domínio direto sobre a camada de persistência:

* **SQL Puro (ADO.NET):** Todas as operações de CRUD, relatórios e regras de negócio no banco foram escritas utilizando queries SQL otimizadas e parametrizadas (prevenção contra *SQL Injection*).
* **Modelagem Relacional:** Estrutura normalizada com diversas tabelas interligadas por Chaves Primárias (PK) e Chaves Estrangeiras (FK), garantindo a integridade referencial dos dados.
* **Consultas Complexas:** Uso extensivo de `INNER JOIN`, `LEFT JOIN` e agregações (`SUM`, `COUNT`) para cruzamento de dados entre turmas, horários e matrículas.

### Principais Tabelas do Sistema:

* `Alunos` & `Professores`
* `Horários` & `Turmas`
* `Usuários`

---

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C# (.NET)
* **Interface Desktop:** Windows Forms / WPF *(ajuste conforme o que você utilizou)*
* **Acesso a Dados:** ADO.NET (SQL Puro)
* **Banco de Dados:** SQLite

---

*Desenvolvido com 💻 e ☕. Feedbacks e contribuições são muito bem-vindos!*
