namespace RemoteManager.Models
{
    /// <summary>
    /// A comprehensive definition of a managed server, used for secure storage.
    /// </summary>
    public record ServerDefinition
    {
        /// <summary>
        /// The primary common name used to identify the server (e.g., WEB-PROD-01).
        /// </summary>
        public string Name { get; init; }

        /// <summary>
        /// The Fully Qualified Domain Name (FQDN) of the server.
        /// </summary>
        public string Hostname { get; init; }

        /// <summary>
        /// The main role or function of the server (e.g., "Database Server," "Load Balancer").
        /// </summary>
        public string Purpose { get; init; }

        /// <summary>
        /// The deployment environment (e.g., "Production," "Staging," "Development").
        /// </summary>
        public string Environment { get; init; } = "Production";

        /// <summary>
        /// The operational status of the server (e.g., "Active," "Standby," "Decommissioned").
        /// </summary>
        public string Status { get; init; } = "Active";

        /// <summary>
        /// The primary IP address used for management and connectivity.
        /// </summary>
        public string PrimaryIP { get; init; }

        /// <summary>
        /// The network subnet where the primary IP address resides.
        /// </summary>
        public string Subnet { get; init; }

        /// <summary>
        /// The MAC address of the primary network interface.
        /// </summary>
        public string MACAddress { get; init; }

        /// <summary>
        /// The type of operating system (e.g., "Windows Server," "Ubuntu Linux").
        /// </summary>
        public string OperatingSystem { get; init; }

        /// <summary>
        /// The specific version or build number of the operating system (e.g., "2022," "22.04 LTS").
        /// </summary>
        public string OSVersion { get; init; }

        /// <summary>
        /// The major application running on the server (e.g., "SQL Server 2019," "Tomcat 9.0").
        /// </summary>
        public string CoreApplication { get; init; }

        /// <summary>
        /// A list of preferred connection protocols (e.g., "SSH," "RDP," "HTTPS").
        /// </summary>
        public List<string> ConnectionMethods { get; init; } = new List<string> { "SSH", "RDP" };

        /// <summary>
        /// A key or identifier used to retrieve the secure administrative credentials from a vault.
        /// </summary>
        public string AdminCredentialKey { get; init; }

        /// <summary>
        /// The hardware manufacturer (e.g., "Dell," "HPE," "VMware").
        /// </summary>
        public string Manufacturer { get; init; }

        /// <summary>
        /// The specific hardware model (e.g., "PowerEdge R640," "DL380 Gen10").
        /// </summary>
        public string Model { get; init; }

        /// <summary>
        /// The manufacturer's serial number (critical for warranty tracking).
        /// </summary>
        public string SerialNumber { get; init; }

        /// <summary>
        /// The number of allocated CPU cores.
        /// </summary>
        public int CpuCores { get; init; }

        /// <summary>
        /// The total amount of allocated RAM in gigabytes.
        /// </summary>
        public int RamGB { get; init; }

        /// <summary>
        /// Specific details related to the Zabbix monitoring configuration.
        /// </summary>
        public ZabbixDetails Zabbix { get; init; } = new ZabbixDetails();

        /// <summary>
        /// The business unit or individual responsible for the server's function.
        /// </summary>
        public string BusinessOwner { get; init; }

        /// <summary>
        /// The financial cost center associated with the server for budgeting.
        /// </summary>
        public string CostCenter { get; init; }

        /// <summary>
        /// The date and time the server definition was added to the inventory.
        /// </summary>
        public DateTime AddedDate { get; init; } = DateTime.UtcNow;
        /// <summary>
        /// Name of the icon to show in the list
        /// </summary>
        public string Icon { get; init; }
    }
}
