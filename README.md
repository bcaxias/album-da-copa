# Álbum da Copa

Aplicativo desktop para gerenciar uma coleção de figurinhas do Álbum da Copa do Mundo de 2026, desenvolvido como projeto em dupla no curso de Sistemas de Informação da UNIFAFIBE.

## Sobre
Aplicação Windows Forms em C# com tema da Copa do Mundo, que permite cadastrar figurinhas, acompanhar a coleção e montar uma lista de desejos. Os dados são salvos em arquivo de texto (.txt).

## Tecnologias
C# · .NET Framework · Windows Forms · Manipulação de arquivos (.txt)

## Funcionalidades
- Tela principal: imagem temática, menu de navegação e rodapé com a versão do aplicativo e os participantes
- Cadastro: foto, nome, seleção, tipo (comum ou especial) e status de obtida e desejada, com validação de campos obrigatórios e mensagem de sucesso ou erro ao salvar
- Listagem: filtros combinados (por nome, figurinhas adquiridas e desejadas) e ações em cada figurinha: marcar como adquirida, marcar como desejada, visualizar o cadastro e excluir com confirmação

## Como executar
1. Instale o Visual Studio com a carga de trabalho de desenvolvimento para desktop com .NET
2. Abra o arquivo `Album da Copa.sln`
3. Execute o projeto (F5)

Não é necessário banco de dados: as informações ficam em arquivo de texto.

## Equipe
- Samuel Vitor de Carvalho: desenvolvimento principal das telas e da lógica do aplicativo
- Bruno Kauã Caxias: testes e validação do sistema, identificando e acompanhando a correção de erros até atender todos os requisitos da atividade

## Observação
Projeto acadêmico, desenvolvido para fins de estudo. As imagens (logo da FIFA, foto de jogador e arte da Copa) pertencem aos seus respectivos donos e foram usadas apenas para fins educacionais.
