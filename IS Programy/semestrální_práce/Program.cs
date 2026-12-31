
string again = "y";

    Console.Clear();
    while (again.ToLower() == "y")
    {

    Console.WriteLine("==== Blackjack ====");

    Random random = new Random();
    var firstCardNumber = random.Next(1, 11);
    var secondCardNumber = random.Next(1, 11);
    var totalCardNumber = firstCardNumber + secondCardNumber;
    var dealerFirstCard = random.Next(1, 11);
    var dealerSecondCard = random.Next(1, 11);
    var dealerTotalCard = dealerFirstCard + dealerSecondCard;

    Console.WriteLine($"Vaše první karta má hodnotu: {firstCardNumber}");
    Console.WriteLine($"Vaše druhá karta má hodnotu: {secondCardNumber}");
    Console.WriteLine($"Celkový počet bodů: {totalCardNumber}");
    Console.WriteLine($"Dealer má první kartu: {dealerFirstCard} a druhá karta je skrytá.");
    
    while (totalCardNumber < 21)
    {
    Console.WriteLine("Chcete další kartu? (zmáčkněte 1 pro 'ano' nebo 0 pro 'ne')");
    int odpověď;
    while(!int.TryParse(Console.ReadLine(), out odpověď) || (odpověď != 0 && odpověď != 1))
    {
        Console.WriteLine("Neplatná odpověď. Zadejte 1 pro 'ano' nebo 0 pro 'ne':");
    }
    if (odpověď == 0)
    {
        break;
    }
    
        int nextCardNumber = random.Next(1, 11);
        totalCardNumber += nextCardNumber;
        Console.WriteLine($"Vaše další karta má hodnotu: {nextCardNumber}");
        Console.WriteLine($"Celkový počet bodů: {totalCardNumber}");

    }

    if(totalCardNumber > 21)
    {
        Console.WriteLine("Překročili jste 21 bodů. Prohráli jste!");
    }
    else if (totalCardNumber == 21)
    {
        Console.WriteLine("Gratulejume získali jste BlackJack!");
    }
    else{

        while (dealerTotalCard < 17)
        {
            Console.WriteLine($"Dealer má karty: {dealerFirstCard} a {dealerSecondCard}. Dealer si bere další kartu.");
            int dealerNextCard = random.Next(1, 11);
            dealerTotalCard += dealerNextCard;
            Console.WriteLine($"Dealerova další karta má hodnotu: {dealerNextCard}");
        }

    if (dealerTotalCard > 21)
    {
        Console.WriteLine("Dealer překročil 21 bodů. Vyhráváte!");
    }
    else if (dealerTotalCard == 21)
    {
        Console.WriteLine("Dealer získal BlackJack. Prohráváte!");
    }
    else
    {
        Console.WriteLine($"Celkový počet bodů dealera je: {dealerTotalCard}");
        if (totalCardNumber > dealerTotalCard)
        {
            Console.WriteLine("Vyhráli jste! Gratulujeme!");
        }
        else if (totalCardNumber < dealerTotalCard)
        {
            Console.WriteLine("Prohráli jste! Dealer vyhrál.");
        }
        else
        {
            Console.WriteLine("Remíza! Nikdo nevyhrál.");
        }
    }

    }

    Console.WriteLine("Chcete-li hrát znovu napište 'y', pokud ne, tak napište cokoliv jiného.");
    again = Console.ReadLine() ?? "";
}