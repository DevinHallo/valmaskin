﻿List<string> votes = [];
while (true)
{
  Console.WriteLine("Vilket parti vill du rösta på?");
  Console.WriteLine("1. Devvas Parti");
  Console.WriteLine("2. Höger Partiet");
  Console.WriteLine("3. Vänster Partiet");
  Console.WriteLine("4. Framåt Partiet");
  Console.WriteLine("5. Bakåt Partiet");
  Console.WriteLine("6. Bästa Partiet");
  string choice = Console.ReadLine();

  if (choice == "q")
  {
    break;
  }
  votes.Add(choice);

  Console.Clear();
}

int DevvasParti = 0;
int HögerPartiet = 0;
int VänsterPartiet = 0;
int FramåtPartiet = 0;
int BakåtPartiet = 0;
int BästaPartiet = 0;

for (int i = 0; i < votes.Count; i++)
{
  string vote = votes[i];
  if (vote == "1")
  {
    DevvasParti++;
  }
  else if (vote == "2")
  {
    HögerPartiet++;
  }
  else if (vote == "3")
  {
    VänsterPartiet++;
  }
  else if (vote == "4")
  {
    FramåtPartiet++;
  }
  else if (vote == "5")
  {
    BakåtPartiet++;
  }
  else if (vote == "6")
  {
    BästaPartiet++;
  }
}

Console.WriteLine("Devvas Parti: " + DevvasParti);
Console.WriteLine("Höger Partiet: " + HögerPartiet);
Console.WriteLine("Vänster Partiet: " + VänsterPartiet);
Console.WriteLine("Framåt Partiet: " + FramåtPartiet);
Console.WriteLine("Bakåt Partiet: " + BakåtPartiet);
Console.WriteLine("Bästa Partiet: " + BästaPartiet);

Console.ReadLine();