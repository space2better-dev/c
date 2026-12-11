using System.Security.Cryptography;

public class Dungeon
{   

    bool isInGame = false;
    int HP = 20;
    int slimeHP = 20;
    int TURN = 0;
    public static void Main()
    {
        var dungeon = new Dungeon();
        
        dungeon.GameRun();
    }

    public void GameRun()
    {
        bool isRunning = true;


        while (isRunning)
        {
            Gamestate();
            isRunning = GameLogic();
        }
    }


    public void Gamestate()
    {
        // Display
        Console.Clear();

        if(!isInGame)
        {
             Console.WriteLine("_______________________________________________________________________________________________________________________________________\nSpaces dungeons! enter options via keyboard to select\n\n start               quit\n_______________________________________________________________________________________________________________________________________");
        }
        else { Console.WriteLine($"_______________________________________________________________________________________________________________________________________\n {CombatText(TURN)}\n\n attack \n_______________________________________________________________________________________________________________________________________");
              Console.WriteLine($" Player: HP {HP}                 Slime: HP {slimeHP}");
              TURN++;
              
         
    }


        

    }
    public bool GameLogic()
    {
        // information
        var error = "this command isnt valid";

        //inputchecker
        string? action = Console.ReadLine();

        //inputhandler main menu
        if(action != null && action.Equals("start"))
        {
            isInGame = true;
        }
        else if(action != null && action.Equals("quit"))
        {
            return false;
        }
        else if(action != null && isInGame && action.Equals("attack"))
        {
            slimeHP --;
            
        }
        else
        {
            GenericResponse(error);
            Console.ReadKey();
        }

        return true;
        
    }

    public string CombatText(int turn)
    {
        if(turn == 0)
        {
         return "a slime lunges at you from the shadows!";
        }
        else return "Slime";
    }


    public void GenericResponse(string responseID)
    {
        Console.WriteLine(responseID);
    }
    
}

