# Messaging.Rabbit

Projeto nasceu como uma alternativa as soluções generalistas como o MassTransit(que é ótima por si).

Em alguns momentos precisamos somente de algo que se conecte e trabalhe de acordo com o principios do message broker que estamos usando no momento.

Então nasce esse projeto como uma alternativa viável, além de a necessidade de se criar uma cultura de Messageria de verdade no mercado brasileiro, porque o que ando vendo por aí, está dificil de se conviver.

Messaging.Rabbit nasce com o próposito, de ser fácil e 100% aderente a Topologia do RabbitMQ.

--------------      --------------      --------------
|  Exchange  |  ->  |   Binding  |  ->  |   Queue    |
--------------      --------------      --------------


[Criando o Ambiente de Teste para Exchange Direct](./docs/pages/ExchangeDirectTopologyTest.md)