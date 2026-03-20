using System.Collections.Generic;

namespace SLD_Plugin_2
{
    public class Node
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    public class Connection
    {
        public string From { get; set; }
        public string To { get; set; }
    }

    public class ConnectivityModel
    {
        public List<Node> Nodes { get; set; } = new List<Node>();
        public List<Connection> Connections { get; set; } = new List<Connection>();
    }
}