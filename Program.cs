using System.Diagnostics;

Console.Clear();
int alirest;
while (true)
{
   Console.WriteLine("Quantos alimentos serão distribuídos?");
  // if (!int.TryParse(Console.ReadLine(), out int alimentosRestantes) || alimentosRestantes <= 0)
   if (!int.TryParse(Console.ReadLine(), out int alirest) || alirest <= 0)
   {
    break;
    }
int raposinha =0;
int picapau =0;
int rodada = 1;

} 
//while (alimentosRestantes > 0)
while (alirest > 0)
{
    if (alirest>= 1)
    {
        
        alirest --;
        picapau ++;
        Console.WriteLine($"{rodada} para você. ");
    }
    else
    {
        break;
    }
    string lraposinha = "";
    int raposinharodada = 0;
    for (int i = 1; i <= rodada; i++)
    {
        if (alirest >= 1)
         {
            alirest--;
            raposinha++;
            raposinharodada++;

            if (lraposinha.Length > 0)
            {
                lraposinha += ", ";
            }
            lraposinha += i;
             }
        else
        {
            
            break; 
        }
    }
     if (raposinharodada > 0)
    {
        Console.WriteLine($"                          {lraposinha} para mim.");
    }
    
    
    rodada++;
}


Console.WriteLine();
Console.WriteLine($"Pica-pau recebeu {picapau} alimento(s).");
Console.WriteLine($"Raposinha recebeu {raposinha} alimento(s).");
Console.WriteLine();
Console.WriteLine("Fim da distribuição.");

