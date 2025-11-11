
# Exchange Direct - Exemplo

Vamos começar criando o nosso vhost, seu usuário e senha.

Assumindo que o ambiente foi montado no seu docker corretamente, lembrando que você pode organizar como bem entender.

```bash
# Criando o vhost
docker exec local-rabbitmq rabbitmqctl add_vhost vhost-exchange-direct-sample
```

```bash
# Criamos o usuário e senha
docker exec local-rabbitmq rabbitmqctl add_user usr_direct xpto1234
```

```bash
# permissões no vhost (configure/write/read = .*)
docker exec local-rabbitmq rabbitmqctl set_permissions -p vhost-exchange-direct-sample usr_direct ".*" ".*" ".*"

#rabbitmqctl help set_permissions se tiver dúvidas, vale procurar na documentação oficial.
```

```bash
# Dando permissão de Administrador para usr_direct
docker exec local-rabbitmq rabbitmqctl set_user_tags usr_direct administrator
```
> [!CAUTION]Aviso
> Nunca reproduzir esses passos em ambiente produtivo, converse sempre com a sua equipe de infra.


