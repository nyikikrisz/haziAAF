using System.ComponentModel.Design;
using System.Threading.Tasks.Dataflow;

char menu()
{
    char szam;
    char[] menupontok = { '0', '1', '2', '3', '4', '5'};
    bool jo;
    do
    {
        jo = false;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("======================Szövi===========================");
        Console.WriteLine("       Az ön barátja a szövegszerkeztésben  ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("[1] A teljes szöveg kiírása");
        Console.WriteLine("[2] Satisztika");
        Console.WriteLine("[3] Hozzáfűzés a szöveg végére");
        Console.WriteLine("[4] Hozzáfűzés a szöveg elejére");
        Console.WriteLine("[5] File törlése");

        Console.WriteLine("[0] Kilépés");
        Console.ResetColor();

        Console.Write("Az ön válasza: ");
        ConsoleKeyInfo key = Console.ReadKey();
        szam = key.KeyChar;
        Console.WriteLine();
        foreach (char c in menupontok)
        {
            if (szam == c)
            {
                jo = true;
                break;
            }
        }
        if (jo == false)
        {
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine("X Az ön által megadott menüpont nem létezik X");
            System.Threading.Thread.Sleep(1000);
        }
               

    } while (jo==false);

    Console.WriteLine();
    return szam;

}

string[] beolvasas_tomb()
{
    string[] sorok = File.ReadAllLines("szoveg.txt");
    List<string> szoveglist = new List<string>();
    
    int szovegIndex = 0;

    for (int i = 0; i < sorok.Length; i++)
    {
        if (sorok[i]!="")
        {
            szoveglist.Add(sorok[i]);
        }

    }
    string[] szoveg = new string[szoveglist.Count];
    for (int i = 0;i<szoveglist.Count; i++)
        szoveg[i]=szoveglist[i];
    return szoveg;
}



string beolvasas_string()
{
    string szoveg="";
    string[] sorok = File.ReadAllLines("szoveg.txt");
    foreach (string s in sorok)
    {
        szoveg= szoveg + s;
        szoveg += "\n";

    }
    return szoveg;
}

void statisztiák(string[] szoveg)
{
	Console.ForegroundColor = ConsoleColor.DarkYellow;
	Console.WriteLine("\t [Statisztiák]");
	Console.ForegroundColor = ConsoleColor.White;

    int mondatok=0;
    char[] maganhangzok = { 'a', 'á', 'e', 'é', 'i', 'í', 'o', 'ó', 'ö', 'ő', 'u', 'ú', 'ü', 'ű' };
    char[] massalhangzok = { 'q', 'w', 'r', 't', 'z', 'p', 's', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'y', 'x', 'c', 'v', 'b', 'n', 'm'};
    int maganhangzoszamlalo = 0;
    int massalhangzoszamlalo = 0;
    int szavak=0;
    for (int i = 0; i < szoveg.Length; i++)
    {
        for (int j = 0; j < szoveg[i].Length; j++)
        {
            if (szoveg[i][j].Equals('.') || szoveg[i][j].Equals('!') || szoveg[i][j].Equals('?'))
                mondatok++;

            if (maganhangzok.Contains(char.ToLower(szoveg[i][j])))
                maganhangzoszamlalo++;

            else if (massalhangzok.Contains(char.ToLower(szoveg[i][j])))
                massalhangzoszamlalo++;

            else if (szoveg[i][j].Equals(' '))
                szavak++;
        }

           

    }


    Console.WriteLine($"Bekezdések: {szoveg.Length}");
    Console.WriteLine($"Mondatok: {mondatok}");
    Console.WriteLine($"szavak: {szavak}");
    Console.WriteLine($"Magánhangzók: {maganhangzoszamlalo}");
    Console.WriteLine($"Massalhangzók: {massalhangzoszamlalo}");

}

void hozzavegere()
{   
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("\t [Szöveg végéreírás]");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Ide kérerem a szöveget (Enter = mentés): ");
    string szoveg=Console.ReadLine();

    if (szoveg.Equals(""))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("---(Üres sort írtál be) A szöveg nem  került mentésre---");
        Console.ForegroundColor = ConsoleColor.White;
        
    }
    else
    { 
        File.AppendAllText("szoveg.txt", $"\n\n{szoveg}");

	    Console.ForegroundColor = ConsoleColor.Green;
	    Console.WriteLine("---A szöveg mentésre került---");
	    Console.ForegroundColor = ConsoleColor.White;
    }
}

void hozzaelejere(string szovege)
{
   
	Console.ForegroundColor = ConsoleColor.DarkYellow;
	Console.WriteLine("\t [Szöveg elejereírás]");
	Console.ForegroundColor = ConsoleColor.White;
	Console.WriteLine("Ide kérerem a szöveget (Enter = mentés): ");
    string szoveg=Console.ReadLine();
    if (szoveg.Equals(""))
    {
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine("---(Üres sort írtál be) A szöveg nem  került mentésre---");
		Console.ForegroundColor = ConsoleColor.White;
	}
    else
    {
	    File.WriteAllText("szoveg.txt", "");

	    File.WriteAllText("szoveg.txt", $"{szoveg}\n");
        File.AppendAllText("szoveg.txt", $"{szovege}");

	    Console.ForegroundColor = ConsoleColor.Green;
	    Console.WriteLine("---A szöveg mentésre került---");
	    Console.ForegroundColor = ConsoleColor.White;
    }

}



void torles()
{
	File.WriteAllText("szoveg.txt", $"");
	Console.WriteLine("A file törlésre került");
}

char menupont;

char tovabb;
bool marad;


do
{
	string[] szoveg = beolvasas_tomb();
	string szovegstr = beolvasas_string();
	marad = true;
    menupont = menu();


    switch(menupont)
    {
        case '1':
			Console.WriteLine(szovegstr);
            Console.ForegroundColor= ConsoleColor.Green;
			Console.WriteLine("--------Nyomj bármit a kilépéshez-------");
            Console.ForegroundColor = ConsoleColor.White;
			ConsoleKeyInfo key = Console.ReadKey();
			tovabb = key.KeyChar;
			break;

		case '2':
			statisztiák(szoveg);
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("--------Nyomj bármit a kilépéshez-------");
			Console.ForegroundColor = ConsoleColor.White;
			key = Console.ReadKey();
			tovabb = key.KeyChar;
			break;

		case '3':
            hozzavegere();
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("--------Nyomj bármit a kilépéshez-------");
			Console.ForegroundColor = ConsoleColor.White;
			key = Console.ReadKey();
			tovabb = key.KeyChar;
			break;

		case '4':
            hozzaelejere(szovegstr);
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("--------Nyomj bármit a kilépéshez-------");
			Console.ForegroundColor = ConsoleColor.White;
			key = Console.ReadKey();
			tovabb = key.KeyChar;
			break;

		case '5':
            torles();
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("--------Nyomj bármit a kilépéshez-------");
			Console.ForegroundColor = ConsoleColor.White;
			key = Console.ReadKey();
			tovabb = key.KeyChar;
			break;

        case '0':
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("---------------Köszönjük hogy a Szövit választotta :)---------------");
            for (int i = 5; i>0; i--)
            {
                Console.WriteLine($"A program kilépteti {i} másodperc mulva");
                Console.SetCursorPosition(0, 10);
				Thread.Sleep(1000);
			}
            marad = false;
				
            

            break;


	}
} while (marad);
Console.WriteLine();



