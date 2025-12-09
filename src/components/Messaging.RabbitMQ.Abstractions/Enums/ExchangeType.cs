namespace Messaging.RabbitMQ.Abstractions.Enums
{     /// <summary>
      /// Representa os tipos de exchange suportados pelo RabbitMQ.
      /// </summary>
    public enum ExchangeType
    {
        /// <summary>
        /// Representa o tipo de exchange <b>Direct</b>.
        /// 
        /// Uma Direct Exchange entrega mensagens para filas cuja
        /// routing key corresponde <b>exatamente</b> à routing key definida no bind.
        ///
        /// <b>Exemplo de uso:</b>
        /// - Routing Key enviada: "order.created"
        /// - Fila vinculada com routing key: "order.created"
        /// 
        /// <b>Comportamento:</b>
        /// A mensagem vai somente para a fila exatamente vinculada
        /// a esta routing key.
        ///
        /// <b>Cenários típicos:</b>
        /// - Fluxos altamente direcionados.
        /// - Distribuição 1:1.
        /// - Processamentos específicos de evento.
        /// </summary>
        Direct,

        /// <summary>
        /// Representa o tipo de exchange <b>Fanout</b>.
        /// 
        /// Uma Fanout Exchange ignora a routing key e entrega
        /// a mensagem para <b>todas</b> as filas vinculadas.
        ///
        /// <b>Exemplo de uso:</b>
        /// - Evento "user.updated" é publicado.
        /// - Todas as filas conectadas recebem o evento independentemente de routing key.
        ///
        /// <b>Comportamento:</b>
        /// Broadcast total.
        ///
        /// <b>Cenários típicos:</b>
        /// - Eventos que precisam ser replicados para múltiplos serviços.
        /// - Logs, notificações gerais, sincronização.
        /// </summary>
        Fanout,

        /// <summary>
        /// Representa o tipo de exchange <b>Topic</b>.
        ///
        /// Uma Topic Exchange permite roteamento baseado em padrões,
        /// com os curingas:
        /// - `*` corresponde a <b>uma</b> palavra
        /// - `#` corresponde a <b>zero ou mais</b> palavras
        ///
        /// <b>Exemplo de bind:</b>
        /// - routing key: "order.*" → recebe "order.created", "order.deleted"
        /// - routing key: "order.#" → recebe "order.created.email.sent"
        ///
        /// <b>Comportamento:</b>
        /// Roteamento flexível baseado em padrões.
        ///
        /// <b>Cenários típicos:</b>
        /// - Eventos hierárquicos.
        /// - Arquiteturas orientadas a domínio.
        /// - Múltiplos consumidores interessados em subsets de eventos.
        /// </summary>
        Topic,

        /// <summary>
        /// Representa o tipo de exchange <b>Headers</b>.
        /// 
        /// Uma Headers Exchange ignora a routing key e decide o
        /// roteamento com base nos <b>headers</b> da mensagem.
        /// Pode usar dois modos:
        /// - "x-match = any": basta um header coincidir
        /// - "x-match = all": todos os headers devem coincidir
        ///
        /// <b>Exemplo de bind:</b>
        /// Cabeçalhos exigidos:
        /// {
        ///     "x-match": "all",
        ///     "tenant": "brasil",
        ///     "priority": "high"
        /// }
        /// 
        /// <b>Mensagem com headers:</b>
        /// { "tenant": "brasil", "priority": "high" }
        ///
        /// <b>Comportamento:</b>
        /// Baseado 100% em headers; rotores avançados.
        ///
        /// <b>Cenários típicos:</b>
        /// - Multitenancy.
        /// - Filtragem baseada em metadados.
        /// - Distribuição dinâmica e altamente customizada.
        /// </summary>
        Headers
    }

}
