string heroName = "Ada";
int health = 70;
int maxHealth = 100;
int gold = 15;
int strength = 6;
int weaponDamage = 3;
bool isRunning = true;

List<string> inventory = new List<string> { "miecz", "mikstura", "łuk" };
ShowInventory(inventory);

while (isRunning)
{
    if (IsGameOver(health))
    {
        Console.WriteLine("Koniec gry.");
        break;
    }

    ShowStatus(heroName, health, maxHealth, gold);
    ShowMenu();

    string command = ReadCommand();

    if (command == "1")
    {
        int damage = CalculateDamage(strength, weaponDamage);
        ShowMessage($"Zadajesz {damage} obrażeń manekinowi.");
    }
    else if (command == "2")
    {
        health = Heal(health, 10, maxHealth);

        ShowMessage($"Odpoczywasz. Masz teraz {health} HP.");
    }
    else
    {
        isRunning = false;
    }
}

void ShowMessage(string text) => Console.WriteLine(text);

int AddGold(int gold, int reward) => gold + reward;

bool HasEnoughGold(int gold, int price) => gold >= price;

bool IsGameOver(int health) => health <= 0;

int Heal(int health, int amount, int maxHealth) => Math.Min(health + amount, maxHealth);

bool CanAfford(int gold, int price) => price >= 0 && HasEnoughGold(gold, price);

int BuyItem(int gold, int price)
{
    if (!CanAfford(gold, price))
    {
        return gold;
    }

    return gold - price;
}

void ShowInventory(List<string> inventory)
{
    ShowPanelTitle("Ekwipunek", ConsoleColor.DarkGreen);
    ShowMessage(string.Join(", ", inventory));
    List<string> longNames = inventory.FindAll(item => item.Length > 5);
    bool hasPotion = inventory.Exists(item => item == "mikstura");
    ShowMessage($"Ponad 5 znaków: {string.Join(", ", longNames)}");
    ShowMessage($"Czy masz miksturę? {hasPotion}");

    List<string> atLeastFive = inventory.FindAll(item => item.Length >= 5);
    bool hasSword = inventory.Exists(item => item == "miecz");
    ShowMessage($"Co najmniej 5 znaków: {string.Join(", ", atLeastFive)}");
    ShowMessage($"Czy masz miecz? {hasSword}");
}

void ShowPanelTitle(string title, ConsoleColor backgroundColor)
{
    Console.BackgroundColor = backgroundColor;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"  {title.ToUpper()}  ");
    Console.ResetColor();
}

void ShowStatus(string name, int health, int maxHealth, int gold)
{
    ShowPanelTitle("Status bohatera", ConsoleColor.DarkBlue);

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Bohater:  ");
    Console.ResetColor();
    Console.WriteLine(name);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.Write("Zdrowie: ");
    Console.ResetColor();
    Console.WriteLine($"{health}/{maxHealth} HP");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.Write("Złoto:    ");
    Console.ResetColor();
    Console.WriteLine(gold);
}

void ShowMenu()
{
    ShowPanelTitle("Menu", ConsoleColor.DarkCyan);
    Console.WriteLine("[1] Atak treningowy");
    Console.WriteLine("[2] Odpoczynek");
    Console.WriteLine("[3] Koniec gry");
}

int CalculateDamage(int strength, int weaponDamage) => strength + weaponDamage;


string ReadCommand()
{
    while (true)
    {
        Console.Write("Wybór: ");
        string? command = Console.ReadLine();

        switch (command)
        {
            case "1":
            case "2":
            case "3":
                return command;

            default:
                Console.WriteLine("Nieznana komenda. Wpisz 1, 2 lub 3.");
                break;
        }
    }
}
