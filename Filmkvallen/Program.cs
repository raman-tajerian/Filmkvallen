int antalPersoner = 5;
int popcorn = 89;
int chips = 45;
int läsk = 35; // Per person
int pizzaTotal = 650;

int pizzaKött = pizzaTotal / antalPersoner;
int köttÄtare = 4;
int pizzaVegetarian = 120;
int totalKöttPizza = pizzaKött * köttÄtare;

int läskTotal = 35 * 4;
int totalKväll = popcorn + chips + läskTotal + totalKöttPizza + pizzaVegetarian;


Console.WriteLine($"Popcorn (stor hink) {popcorn}");
Console.WriteLine($"Chips {chips}");
Console.WriteLine($"Läsk per person {läsk}");
Console.WriteLine($"Köttpizzor delat på 4 kostade {totalKöttPizza}");
Console.WriteLine($"För dig som är vegetarian {pizzaVegetarian}");
Console.WriteLine($"Total läsk kostar {läskTotal}");
Console.WriteLine($"Priset för hela kvällen blev {totalKväll}");




Console.WriteLine($"Kvittot");
Console.WriteLine($"=== Filmkvällen ===");
Console.WriteLine($"Popcorn:         {popcorn}");
Console.WriteLine($"Chips:           {chips}");
Console.WriteLine($"Läsk (x4)        {läskTotal}");
Console.WriteLine($"Pizzorna:        {pizzaTotal + pizzaVegetarian}");
Console.WriteLine($"-------------------------");
Console.WriteLine($"Totalt:          {totalKväll}");
Console.WriteLine($"Per person:      {totalKväll / antalPersoner}");

