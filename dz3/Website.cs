using System.Xml.Linq;

namespace dz3
{
    internal class Website
    {
        string name_;
        string url_;
        string description_;
        string ip_;

        public Website() 
        {
            name_ = "Unspecified";
            url_ = "Unspecified";
            description_ = "Unspecified";
            ip_ = "Unspecified";
        }
        public Website(string name, string url, string description, string ip)
        {
            name_ = name;
            url_ = url;
            description_ = description;
            ip_ = ip;
        }
        public void enter()
        {
            Console.Write("Enter website's name: ");
            name_ = Console.ReadLine();
            Console.Write("Enter website's url: ");
            url_ = Console.ReadLine();
            Console.Write("Enter website's description: ");
            description_ = Console.ReadLine();
            Console.Write("Enter website's ip address: ");
            ip_ = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Company {name_} \nUrl: {url_} \nDescription: {description_} \nIp: {ip_}\n";
        }

    }
}
