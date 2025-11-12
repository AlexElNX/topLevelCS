namespace dz3
{
    internal class Magazine
    {
        string name_;
        string year_;
        string description_;
        string phoneNumber_;
        string email_;

        public Magazine()
        {
            name_ = "Unspecified";
            year_ = "Unspecified";
            description_ = "Unspecified";
            phoneNumber_ = "Unspecified";
            email_ = "Unspecified";
        }
        public Magazine(string name, string year, string description, string phoneNumber, string email)
        {
            name_ = name;
            year_ = year;
            description_ = description;
            phoneNumber_ = phoneNumber;
            email_ = email;
        }

        public void enter()
        {
            Console.Write("Enter magazine's name: ");
            name_ = Console.ReadLine();
            Console.Write("Enter the year of publication of the magazine: ");
            year_ = Console.ReadLine();
            Console.Write("Enter magazine's description: ");
            description_ = Console.ReadLine();
            Console.Write("Enter contact phone number: ");
            phoneNumber_ = Console.ReadLine();
            Console.Write("Enter email address: ");
            email_ = Console.ReadLine();
        }
        public override string ToString()
        {
            return $"Magazine {name_} \nYear: {year_} \nDescription: {description_} \nPhone number: {phoneNumber_} \nEmail: {email_}\n";
        }
    }
}
