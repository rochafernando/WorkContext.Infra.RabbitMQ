# Messaging.Rabbit

Projeto nasceu como uma alternativa as soluções generalistas e opinativas como o MassTransit(ótima por si só, mas não serve para todos os contextos).

Em alguns momentos precisamos somente de algo que trabalhe de acordo com os principios do message broker que estamos usando no momento, então, nasce esse projeto como uma alternativa viável para gerenciamento e orquestração de fluxos de filas com RabbitMQ, com o propósito e talvez prentensão, de criar uma cultura de messageria de verdade no mercado brasileiro.

Messaging.Rabbit nasce com o próposito, de ser fácil e 100% aderente a Topologia do RabbitMQ, e livre de opiniões.

--------------      --------------      --------------
|  Exchange  |  ->  |   Binding  |  ->  |   Queue    |
--------------      --------------      --------------


[Criando o Ambiente de Teste para Exchange Direct](./docs/pages/ExchangeDirectTopologyTest.md)