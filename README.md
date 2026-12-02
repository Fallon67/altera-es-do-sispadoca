# SisPadoca — versão completa corrigida

Aplicativo desktop Windows Forms em C# para cadastro de cidadãos, alimentos, estoque e distribuição.

## O que mudou em relação ao código-base

- Removida a dependência obrigatória de MySQL e da configuração `App.config`.
- Banco SQLite criado automaticamente no primeiro início.
- Corrigidos os campos inconsistentes do DAO antigo (por exemplo, `telefone` inexistente e condição `nome LIKE` sem espaço).
- Cadastro e edição de cidadãos, com CPF e localização.
- Estados brasileiros pré-cadastrados.
- Municípios carregados sob demanda pela API oficial do IBGE e armazenados localmente para reutilização.
- Cadastro/edição de alimentos com código, categoria, unidade, lote, validade, quantidade e estoque mínimo.
- Registro de distribuição com validação de estoque e baixa dentro de transação.
- Painel com indicadores e histórico de distribuição.
- Interface criada por código, sem arquivos `.resx` de formulários sujeitos ao bloqueio Mark of the Web.

## Requisitos

- Windows 10 ou 11.
- Visual Studio 2022 atualizado, com a carga de trabalho **Desenvolvimento para desktop com .NET**.
- SDK do .NET 8 SDK instalado.
- Internet na primeira consulta de municípios de cada estado (os municípios consultados ficam salvos localmente).
- NuGet acessível para restaurar `Microsoft.Data.Sqlite`.

## Executar passo a passo

1. Extraia `SisPadoca_Completo.zip` para uma pasta simples, por exemplo `C:\Projetos\SisPadoca`.
2. Abra `SisPadoca.sln` no Visual Studio.
3. Aguarde a restauração dos pacotes NuGet. Se não ocorrer, clique com o botão direito na solução e escolha **Restaurar Pacotes NuGet**.
4. No menu **Compilar**, escolha **Recompilar Solução**.
5. Defina `SisPadoca` como projeto de inicialização, se necessário.
6. Pressione `F5` para executar ou `Ctrl + F5` para executar sem depuração.

## Primeiro uso

1. Abra a aba **Cidadãos** e cadastre um cidadão. Informe CPF com 11 dígitos, nome, estado e município.
2. A lista de municípios é obtida da API do IBGE ao selecionar o estado. É necessário estar conectado à internet na primeira consulta.
3. Abra **Alimentos / Estoque** e cadastre um alimento com código, descrição, unidade, quantidade inicial e estoque mínimo.
4. Abra **Distribuição**, selecione cidadão e alimento, informe a quantidade e registre.
5. O sistema verifica o estoque, registra a operação e reduz a quantidade disponível.
6. O painel e o histórico são atualizados automaticamente.

## Onde fica o banco de dados

O banco é criado automaticamente em:

`%LOCALAPPDATA%\SisPadoca\sispadoca.db`

Para abrir essa pasta, cole `%LOCALAPPDATA%\SisPadoca` na barra de endereço do Explorador de Arquivos.

Faça cópias de segurança desse arquivo para preservar os dados. Para reiniciar o sistema do zero, feche o aplicativo e apague o arquivo `sispadoca.db`.

## Observações

- O projeto usa .NET 8 (`net8.0-windows`) e Microsoft.Data.Sqlite 8.0.11. Não é necessário instalar o .NET 10 SDK. O Visual Studio 2022 deve estar atualizado e ter suporte ao .NET 8.
- A aplicação foi preparada para compilar no Windows com o SDK e os pacotes restaurados. Este ambiente de geração não dispõe do Visual Studio/SDK Windows para executar um build real.
- A API do IBGE fornece os municípios oficiais. Os dados são gravados na base local para consultas posteriores.
