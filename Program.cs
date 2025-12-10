using System.Globalization;

namespace SimpleATM
{
    
    public class Transaction
    {
        public DateTime Time { get; set; }
        public string Type { get; set; } 
        public decimal Amount { get; set; }
        public string Details { get; set; }

        public Transaction(DateTime time, string type, decimal amount, string details = "")
        {
            Time = time;
            Type = type;
            Amount = amount;
            Details = details;
        }

        public override string ToString()
        {
            return $"{Time:yyyy-MM-dd HH:mm:ss} | {Type.PadRight(12)} | {Amount,8:0.00} AZN | {Details}";
        }
    }

   
    public class Card
    {
        public string PAN { get; set; }           
        public string PIN { get; set; }           
        public string CVC { get; set; }           
        public string ExpireDate { get; set; }    
        public decimal Balance { get; set; }

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();

        public Card(string pan, string pin, string cvc, string expireDate, decimal balance)
        {
            PAN = pan;
            PIN = pin;
            CVC = cvc;
            ExpireDate = expireDate;
            Balance = balance;
        }
    }

   
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public Card CreditCard { get; set; }

        public User(int id, string name, string surname, int age, decimal salary, Card card)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Age = age;
            Salary = salary;
            CreditCard = card;
        }
    }

  
    public class Bank
    {
        public List<User> Clients { get; private set; } = new List<User>();

        public Bank(List<User> initialClients)
        {
            Clients = initialClients;
        }

        public void ShowCardBalance(Card card)
        {
            Console.WriteLine($"Kart PAN: {card.PAN} - Balans: {card.Balance:0.00} AZN");
        }

        public Card FindCardByPIN(string pin)
        {
            return Clients.Select(c => c.CreditCard).FirstOrDefault(card => card.PIN == pin);
        }

        public Card FindCardByPAN(string pan)
        {
            return Clients.Select(c => c.CreditCard).FirstOrDefault(card => card.PAN == pan);
        }

        public User FindUserByCard(Card card)
        {
            return Clients.FirstOrDefault(u => u.CreditCard == card);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = SetupBankWithUsers();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("---- Xoş gəlmisiniz ----");
                Console.Write("Zəhmət olmasa PIN daxil edin (4 rəqəm) (çıxış üçün 'exit'): ");
                string inputPin = Console.ReadLine()?.Trim();

                if (string.Equals(inputPin, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Proqramdan çıxılır. Sağ olun.");
                    return;
                }

                if (string.IsNullOrEmpty(inputPin))
                {
                    continue;
                }

                Card currentCard = bank.FindCardByPIN(inputPin);

                if (currentCard == null)
                {
                    Console.WriteLine("Bu PIN koda aid kart tapılmadı. Yenidən cəhd edin.");
                    Pause();
                    continue;
                }

                User currentUser = bank.FindUserByCard(currentCard);

                Console.WriteLine($"\n{currentUser.Name} {currentUser.Surname}, xoş gəlmisiniz! Zəhmət olmasa aşağıdakılardan birini seçin.");

                bool logout = false;
                while (!logout)
                {
                    Console.WriteLine("\n1. Balans");
                    Console.WriteLine("2. Nağd pul");
                    Console.WriteLine("3. Edilən əməliyyatların siyahısı");
                    Console.WriteLine("4. Kartdan karta köçürmə");
                    Console.WriteLine("5. Çıxış (başqa PIN daxil et)");
                    Console.Write("Seçiminiz: ");
                    string choice = Console.ReadLine()?.Trim();

                    switch (choice)
                    {
                        case "1":
                            ShowBalance(bank, currentCard);
                            break;
                        case "2":
                            CashWithdrawal(bank, currentCard);
                            break;
                        case "3":
                            ShowTransactions(currentCard);
                            break;
                        case "4":
                            CardToCardTransfer(bank, currentCard);
                            break;
                        case "5":
                            logout = true;
                            Console.WriteLine("Çıxış edilir...");
                            Pause();
                            break;
                        default:
                            Console.WriteLine("Yanlış seçim, yenidən cəhd edin.");
                            break;
                    }
                }
            }
        }

        static Bank SetupBankWithUsers()
        {
            
            var users = new List<User>
            {
                new User(1, "Elvin", "Mammadov", 28, 1200m,
                    new Card("4000123412341234", "1234", "321", "06/24", 500m)),
                new User(2, "Aysel", "Aliyeva", 24, 900m,
                    new Card("4000567812345678", "4321", "654", "11/25", 1500m)),
                new User(3, "Murad", "Huseynov", 31, 2000m,
                    new Card("4000987612349876", "1111", "111", "03/26", 50m)),
                new User(4, "Nigar", "Rzayeva", 27, 1800m,
                    new Card("4000765432107654", "2222", "222", "12/24", 1000m)),
                new User(5, "Tural", "Quliyev", 35, 2500m,
                    new Card("4000654321096543", "9999", "333", "09/26", 300m)),
            };

            
            foreach (var u in users)
            {
                u.CreditCard.Transactions.Add(new Transaction(DateTime.Now.AddDays(-2), "Init Balance", u.CreditCard.Balance, "Başlanğıc balans"));
            }

            return new Bank(users);
        }

        static void ShowBalance(Bank bank, Card card)
        {
            bank.ShowCardBalance(card);
         
            card.Transactions.Add(new Transaction(DateTime.Now, "Balance Check", 0m, "İstifadəçi balansı yoxladı"));
            Pause();
        }

        static void CashWithdrawal(Bank bank, Card card)
        {
            Console.WriteLine("\nNağd pul çıxarmaq üçün məbləğ seçin:");
            Console.WriteLine("1. 10 AZN");
            Console.WriteLine("2. 20 AZN");
            Console.WriteLine("3. 50 AZN");
            Console.WriteLine("4. 100 AZN");
            Console.WriteLine("5. Digər (əl ilə daxil et)");
            Console.Write("Seçiminiz: ");
            string sel = Console.ReadLine()?.Trim();
            decimal amount = 0m;

            switch (sel)
            {
                case "1": amount = 10m; break;
                case "2": amount = 20m; break;
                case "3": amount = 50m; break;
                case "4": amount = 100m; break;
                case "5":
                    Console.Write("Çıxarmaq istədiyiniz məbləği AZN ilə daxil edin: ");
                    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0)
                    {
                        Console.WriteLine("Yanlış məbləğ daxil edildi.");
                        Pause();
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Yanlış seçim.");
                    Pause();
                    return;
            }

            try
            {
                WithdrawFromCard(card, amount);
                Console.WriteLine($"Uğurla {amount:0.00} AZN çıxarıldı. Yeni balans: {card.Balance:0.00} AZN");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Xəta: " + ex.Message);
            }

            Pause();
        }

        static void WithdrawFromCard(Card card, decimal amount)
        {
            if (amount <= 0) throw new InvalidOperationException("Məbləğ müsbət olmalıdır.");
            if (amount > card.Balance) throw new InvalidOperationException("Balansda yetərli qədər məbləğ yoxdur.");
            card.Balance -= amount;
            card.Transactions.Add(new Transaction(DateTime.Now, "Withdrawal", amount, "ATM çıxarışı"));
        }

        static void ShowTransactions(Card card)
        {
            Console.WriteLine("\nƏməliyyat siyahısı - müddət seçin:");
            Console.WriteLine("1. Son 1 gün");
            Console.WriteLine("2. Son 5 gün");
            Console.WriteLine("3. Son 10 gün");
            Console.Write("Seçiminiz: ");
            string sel = Console.ReadLine()?.Trim();
            int days = 1;
            switch (sel)
            {
                case "1": days = 1; break;
                case "2": days = 5; break;
                case "3": days = 10; break;
                default:
                    Console.WriteLine("Yanlış seçim. Default olaraq son 1 gün göstərilir.");
                    days = 1; break;
            }

            DateTime from = DateTime.Now.AddDays(-days);
            var filtered = card.Transactions.Where(t => t.Time >= from).OrderByDescending(t => t.Time).ToList();

            Console.WriteLine($"\nSon {days} gündəki əməliyyatlar (ümumi: {filtered.Count}):");
            if (!filtered.Any())
            {
                Console.WriteLine("Heç bir əməliyyat tapılmadı.");
            }
            else
            {
                foreach (var t in filtered)
                {
                    Console.WriteLine(t.ToString());
                }
            }

            Pause();
        }

        static void CardToCardTransfer(Bank bank, Card fromCard)
        {
            Console.Write("\nKöçürmə etmək istədiyiniz kartın PAN-ını daxil edin (16 rəqəm): ");
            string destPAN = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(destPAN))
            {
                Console.WriteLine("PAN daxil edilmədi.");
                Pause();
                return;
            }

            if (destPAN == fromCard.PAN)
            {
                Console.WriteLine("Eyni karta köçürmə etmək olmaz.");
                Pause();
                return;
            }

            Card destCard = bank.FindCardByPAN(destPAN);
            if (destCard == null)
            {
                Console.WriteLine("Göstərilən PAN ilə kart tapılmadı.");
                Pause();
                return;
            }

            Console.Write("Köçürmək istədiyiniz məbləği AZN ilə daxil edin: ");
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Yanlış məbləğ daxil edildi.");
                Pause();
                return;
            }

            try
            {
                if (amount > fromCard.Balance) throw new InvalidOperationException("Balansda yetərli qədər məbləğ yoxdur.");
                fromCard.Balance -= amount;
                destCard.Balance += amount;

                fromCard.Transactions.Add(new Transaction(DateTime.Now, "Transfer Out", amount, $"To PAN {destCard.PAN}"));
                destCard.Transactions.Add(new Transaction(DateTime.Now, "Transfer In", amount, $"From PAN {fromCard.PAN}"));

                Console.WriteLine($"Uğurla {amount:0.00} AZN köçürüldü. Yeni balansınız: {fromCard.Balance:0.00} AZN");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Xəta: " + ex.Message);
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nDavamedilməsi üçün enter düyməsini basın...");
            Console.ReadLine();
        }
    }
}
