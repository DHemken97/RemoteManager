namespace RemoteManager.Models
{
    /// <summary>
    /// Details specific to the server's configuration within the Zabbix monitoring system.
    /// </summary>
    public record ZabbixDetails
    {
        /// <summary>
        /// The unique ID assigned to the host by the Zabbix API (e.g., "10084").
        /// </summary>
        public string HostId { get; init; }

        /// <summary>
        /// The Zabbix Host Group ID this server belongs to.
        /// </summary>
        public string HostGroupId { get; init; }

        /// <summary>
        /// Overall status indicating if the host should be actively monitored.
        /// </summary>
        public bool IsMonitored { get; init; } = true;

        /// <summary>
        /// The Zabbix host status flag (e.g., '0' for monitored, '1' for unmonitored).
        /// </summary>
        public string Status { get; init; } = "enabled";

        /// <summary>
        /// The last recorded Zabbix error message (e.g., agent unreachable, configuration error).
        /// </summary>
        public string ErrorMessage { get; init; }

        /// <summary>
        /// The version of the Zabbix Agent installed on the server.
        /// </summary>
        public string AgentVersion { get; init; }

        /// <summary>
        /// The IP address Zabbix uses to connect to the agent interface.
        /// </summary>
        public string AgentInterfaceIP { get; init; }

        /// <summary>
        /// The port used by the Zabbix Agent (default is 10050).
        /// </summary>
        public int AgentInterfacePort { get; init; } = 10050;

        /// <summary>
        /// A list of Zabbix template names linked to this host.
        /// </summary>
        public List<string> TemplateNames { get; init; } = new List<string>();
    }
}
