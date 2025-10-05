using App;
/*
A user needs to be able to register an account
A user needs to be able to log out.
A user needs to be able to log in.
A user needs to be able to upload information about the item they wish to trade.
A user needs to be able to browse a list of other users items.
A user needs to be able to request a trade for other users items.
A user needs to be able to browse trade requests.
A user needs to be able to accept a trade request.
A user needs to be able to deny a trade request.
A user needs to be able to browse completed requests.
*/



class Program
{

    static List<Trade> trades = new List<Trade>(); // Lista över alla trades i systemet.

    static List<User> users = new List<User>(); // Lista över alla registrerade användare.
    static User? loggedInUser = null; // Håller reda på vem som är inloggad, null = ingen inloggad

    static void Main()
    {
        bool running = true;

        while (running) // Huvudloopen för hela programmet.
        {
            if (loggedInUser == null) // Om ingen är inloggad, visa själva gästmenyn som står nedanför.
            {
                Console.WriteLine("\n - MENY -");
                Console.WriteLine("1. Registrera nytt konto");
                Console.WriteLine("2. Logga in");
                Console.WriteLine("3. Avsluta");
                Console.Write("Val: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Register(); break;
                    case "2": Login(); break;
                    case "3": running = false; break; // Avslutar programmet helt när man väljer alternativ 3.
                }
            }
            else // Visar full meny nedanför om en användare är inloggad.
            {
                Console.WriteLine("\nDu är inloggad som " + loggedInUser.Email);
                Console.WriteLine("1. Logga ut");
                Console.WriteLine("2. Ladda upp nytt item");
                Console.WriteLine("3. Visa mina items");
                Console.WriteLine("4. Bläddra bland andra användares items");
                Console.WriteLine("5. Skicka trade request");
                Console.WriteLine("6. Visa alla trades");
                Console.WriteLine("7. Hantera trades");
                Console.WriteLine("8. Visa slutförda trades");





                Console.Write("Val: ");
                var choice = Console.ReadLine(); // Läser av vilket val användaren väljer.

                switch (choice) // Kollar av efter valt val vilken metod nedan som ska köras.
                {
                    case "1": Logout(); break;
                    case "2": UploadItem(); break;
                    case "3": ShowMyItems(); break;
                    case "4": BrowseOtherUsersItems(); break;
                    case "5": RequestTrade(); break;
                    case "6": ShowAllTrades(); break;
                    case "7": HandleTrades(); break;
                    case "8": ShowCompletedTrades(); break;




                }
            }
        }
    }

    static void Register() // Regisrerar ny användare.
    {
        Console.Write("E-post: ");
        var email = Console.ReadLine();
        Console.Write("Lösenord: ");
        var password = Console.ReadLine();

        // Kolla om e-post redan finns
        bool exists = false;
        foreach (var user in users)
        {
            if (user.Email == email)
            {
                exists = true;
                break; // Om en match hittas, avbryts loopen.
            }
        }

        if (exists)
        {
            Console.WriteLine("E-post redan registrerad!");
            return; // Avbryt registrering ifall samma e-post registreras igen.
        }

        // Skapar ny användare och läggs till i listan
        users.Add(new User(email, password));
        Console.WriteLine("Konto skapat!");
    }

    static void Login() // Loggar in en användare
    {
        Console.Write("E-post: ");
        var email = Console.ReadLine();
        Console.Write("Lösenord: ");
        var password = Console.ReadLine();

        User user = null; // ingen användare hittad än

        foreach (var i in users) // Loppar igenom alla användare för att hitta en matchning.
        {
            if (i.Email == email && i.CheckPassword(password))
            {
                user = i;   // vi hittade användaren
                break;      // sluta loopen direkt
            }
        }

        // NOm en användare hittades.
        if (user != null)
        {
            loggedInUser = user; // Sparar vem som är inloggad.
            Console.WriteLine($"Inloggad som {user.Email}!");
        }
        else
        {
            Console.WriteLine("Fel inloggningsuppgifter");
        }

    }

    static void Logout() // Logga ut.
    {
        loggedInUser = null; // Ingen användare är nu inloggad!
        Console.WriteLine("Du har loggat ut.");
    }

    static void UploadItem() // Ladda upp ett nytt item.
    {
        Console.Write("Ange namn på item: ");
        string name = Console.ReadLine();
        Console.Write("Ange beskrivning: ");
        string description = Console.ReadLine();

        Item newItem = new Item(name, description);
        loggedInUser.Inventory.Add(newItem); // Lägger till item i den inloggade användarens inventory

        Console.WriteLine($"Item '{name}' uppladdad!");
    }

    static void ShowMyItems() // Visar den inloggade användarens items.
    {
        Console.WriteLine("\n Dina Items : ");
        if (loggedInUser.Inventory.Count == 0)
        {
            Console.WriteLine("Inga items uppladdade ännu.");
        }
        else
        {
            foreach (var item in loggedInUser.Inventory)
            {
                Console.WriteLine(item); // Anropar ToString(); för att göra om ett objekt till text/string.
            }
        }
    }

    static void BrowseOtherUsersItems() // Visar andra användares items.
    {
        Console.WriteLine("\n Andras items : ");

        bool foundAny = false;

        foreach (var user in users)
        {
            // hoppar över den som är inloggad för att endast se de andra användarnas items.
            if (user == loggedInUser)
                continue;

            if (user.Inventory.Count > 0)
            {
                Console.WriteLine($"\n{user.Email} har följande items:");
                foreach (var item in user.Inventory)
                {
                    Console.WriteLine(" - " + item);
                }
                foundAny = true;
            }
        }

        if (!foundAny) // Om ingen har lagt till några items.
        {
            Console.WriteLine("Inga andra användare har lagt upp några items ännu.");
        }
    }

    static void RequestTrade() // Skickar trade request.
    {
        Console.WriteLine("\n Gör en Trade!");

        // Lista alla andra användares items
        var otherUsers = users.Where(u => u != loggedInUser && u.Inventory.Count > 0).ToList(); // Listar alla andra användares items.

        if (otherUsers.Count == 0)
        {
            Console.WriteLine("Inga andra användare har lagt upp items! ");
            return;
        }

        int index = 1;
        Dictionary<int, (User, Item)> itemMap = new Dictionary<int, (User, Item)>();

        foreach (var user in otherUsers)
        {
            foreach (var item in user.Inventory) // Skapar en lista med items + ägaren som ett val.
            {
                Console.WriteLine($"{index}. {item.Name} ({item.Description}) - Ägare: {user.Email}");
                itemMap[index] = (user, item);
                index++;
            }
        }

        Console.Write("Välj item-nummer att skicka trade request för : "); // Låter användaren välja vilket item att skciak trade request för genom att välja ett nummer som är kopplat till ett visst item och ägare.
        if (int.TryParse(Console.ReadLine(), out int choice) && itemMap.ContainsKey(choice))
        {
            var (owner, item) = itemMap[choice];

            var trade = new Trade(loggedInUser, owner, item);
            trades.Add(trade);

            Console.WriteLine($"Trade request skickad till {owner.Email} för item '{item.Name}'!");
        }
        else
        {
            Console.WriteLine("Ogiltigt val.");
        }
    }

    static void ShowAllTrades() // Visar alla trades.
    {
        Console.WriteLine("\n Alla trades i systemet : ");

        if (trades.Count == 0)
        {
            Console.WriteLine("Inga trades har skickats ännu!");
            return;
        }

        foreach (var trade in trades)
        {
            Console.WriteLine(trade.ToString());
        }
    }

    static void HandleTrades() // Hantera inkommande trades genom Accept eller Deny.
    {
        foreach (var trade in trades)
        {
            if (trade.Receiver == loggedInUser && trade.Status == Trade.TradeStatus.Pending) // Endast trades som är riktade till den inloggade användaren och som väntar svar.
            {
                Console.WriteLine($"\nTrade från {trade.Sender.Email} för {trade.Item.Name}");
                Console.Write("Acceptera (Accept) eller Neka (Deny): ");
                string? input = Console.ReadLine()?.ToUpper();

                if (input == "Accept")
                {
                    trade.Status = Trade.TradeStatus.Accepted; // Sätter trade som accepterad efter användaren skrvit "Accept"
                    Console.WriteLine("Trade accepterad!");
                }
                else if (input == "Deny")
                {
                    trade.Status = Trade.TradeStatus.Denied; // Sätter trade som nekad efter användaren skrivit "Deny"
                    Console.WriteLine("Trade nekad!");
                }
                else
                {
                    Console.WriteLine("Ogiltigt val, ingen ändring gjord.");
                }
            }
        }
    }

    static void ShowCompletedTrades() // Visar slutförda trades.
    {
        Console.WriteLine("\n Dina slutförda trades : ");

        bool hasCompleted = false;

        foreach (var trade in trades)
        {
            if ((trade.Sender == loggedInUser || trade.Receiver == loggedInUser) && trade.Status != Trade.TradeStatus.Pending) // Kollar om du är avsändare eller mottagare och att traden inte är pending(väntar på svar).

            {
                Console.WriteLine(trade.ToString());
                hasCompleted = true;
            }
        }

        if (!hasCompleted) // Om inga trades är slutförda!.
        {
            Console.WriteLine("Inga slutförda trades ännu.");
        }
    }





}

/*

Vissa val jag har gjort och varför ?

Jag har satt loggedInUser som null när ingen är iunloggad frö att man enkelt ska kunna skilja mellan "gäst menyn" och "användarmenyn".

Har använt bool foundAny i BrowseOtherUsersItems för att vi inte vet om det finns några items i början men om det hittas under loopen så ändras foundAny till true och om den fortfarande är false i slutet så skriver den ut ett meddelande.

Använde mig av Dictionary<int, (User, Item)> i RequestTrade() för att enkelt kunna koppla varje item till en unik siffra så att användaren enkelt ska kun na välja ett specifikt item med hjälp av själva siffran.

Använde TradeStatus enum för att enkelt och smidigt hantera statusen på alla trades som tex pending, accepted eller denied.

Körde alla metoder spererade för att det kändes enklare och gör koden enklare att läsa enligt mig. 

Använde ToString() på trade/item för att omvandla objekt till text när det skrivs ut i terminalen med Console.WriteLine(). Genom att då lägga till tex Trade ochItem i där så kan vi bestämma vad som srkivs ut som text istället för att bara visa klassernas namn.

*/
