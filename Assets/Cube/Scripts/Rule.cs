using KModkit;
using System.Linq;

public enum Operation 
{ 
    Add,
    Subtract,
    Multiply,
    Divide
}

public enum Edgework
{
    //Batteriess
    AABatteries,
    DBatteries,
    Batteries,
    BatteryHolders,

    //Ports
    Ports,
    DistinctPorts,
    PortPlates,
    RCAPort,
    SerialPort,
    DVIPort,
    PS2Port,
    ParallelPort,
    RJPort,

    //Indicator
    Indicators,
    LitIndicators,
    UnlitIndicators,

    //Serial number
    SerialDigitCount,
    SerialDigitSum,
    SerialLetters,
    SerialConsonants,
    SerialVowels,
    SerialPrimeCount,
    SerialDigitalRoot,

    //modules
    Modules,
    NeedyModules,
    NonNeedyModules,
    SolvedModules,
    UnSolvedModules,

    //Other
    Two,
    Four,
    Eight,
}

public class Rule {
    public Operation operation;
    public Edgework edgework;

    public Rule(Operation operation, Edgework edgework)
    {
        this.operation = operation;
        this.edgework = edgework;
    }

    public int GetEdgeworkNum(KMBombInfo bomb)
    {
        switch (edgework)
        { 
            case Edgework.AABatteries:
                return 2 * (bomb.GetBatteryCount() - bomb.GetBatteryHolderCount());
            case Edgework.DBatteries:
                return 2 * bomb.GetBatteryHolderCount() - bomb.GetBatteryCount();
            case Edgework.Batteries:
                return bomb.GetBatteryCount();
            case Edgework.BatteryHolders:
                return bomb.GetBatteryHolderCount();
            case Edgework.Ports:
                return bomb.GetPortCount();
            case Edgework.DistinctPorts:
                return bomb.GetPorts().Distinct().Count();
            case Edgework.PortPlates:
                return bomb.GetPortPlateCount();
            case Edgework.RCAPort:
                return bomb.GetPorts().Count(x => x.ToUpper() == "STEREORCA");
            case Edgework.PS2Port:
                return bomb.GetPorts().Count(x => x.ToUpper() == "PS2");
            case Edgework.SerialPort:
                return bomb.GetPorts().Count(x => x.ToUpper() == "SERIAL");
            case Edgework.DVIPort:
                return bomb.GetPorts().Count(x => x.ToUpper() == "DVI");
            case Edgework.ParallelPort:
                return bomb.GetPorts().Count(x => x.ToUpper() == "PARALLEL");
            case Edgework.RJPort:
                return bomb.GetPorts().Count(x => x.ToUpper() == "RJ45");
            case Edgework.Indicators:
                return bomb.GetIndicators().Count();
            case Edgework.LitIndicators:
                return bomb.GetOnIndicators().Count();
            case Edgework.UnlitIndicators:
                return bomb.GetOffIndicators().Count();
            case Edgework.SerialDigitCount:
                return bomb.GetSerialNumberNumbers().Count();
            case Edgework.SerialDigitSum:
                return bomb.GetSerialNumberNumbers().Sum();
            case Edgework.SerialLetters:
                return bomb.GetSerialNumberLetters().Count();
            case Edgework.SerialConsonants:
                return bomb.GetSerialNumberLetters().Count(x => !"AEIOU".Contains(x));
            case Edgework.SerialVowels:
                return bomb.GetSerialNumberLetters().Count(x => "AEIOU".Contains(x));
            case Edgework.SerialPrimeCount:
                return bomb.GetSerialNumberNumbers().Count(x => x == 2 || x == 3 || x == 5 || x == 7);
            case Edgework.SerialDigitalRoot:
                return bomb.GetSerialNumberNumbers().Sum() % 9 == 0 ? 9 : bomb.GetSerialNumberNumbers().Sum() % 9;
            case Edgework.Modules:
                return bomb.GetModuleNames().Count();
            case Edgework.NeedyModules:
                return bomb.GetModuleNames().Count() - bomb.GetSolvableModuleIDs().Count();
            case Edgework.NonNeedyModules:
                return bomb.GetSolvableModuleIDs().Count();
            case Edgework.SolvedModules:
                return bomb.GetSolvedModuleIDs().Count();
            case Edgework.UnSolvedModules:
                return bomb.GetSolvableModuleIDs().Count() - bomb.GetSolvedModuleIDs().Count();
            case Edgework.Two:
                return 2;
            case Edgework.Four:
                return 4;
            case Edgework.Eight:
                return 8;
            default:
                throw new System.Exception(string.Format("Invalid edgework: {0}", edgework));
        }
    }

    public string GetEdgeworkName()
    {
        switch (edgework)
        {
            case Edgework.AABatteries:
                return "AA batteries";
            case Edgework.DBatteries:
                return "D batteries";
            case Edgework.Batteries:
                return "batteries";
            case Edgework.BatteryHolders:
                return "battery holders";
            case Edgework.Ports:
                return "ports";
            case Edgework.DistinctPorts:
                return "distinct ports";
            case Edgework.PortPlates:
                return "port plates";
            case Edgework.RCAPort:
                return "Stereo RCA ports";
            case Edgework.PS2Port:
                return "PS/2 ports";
            case Edgework.SerialPort:
                return "Serial ports";
            case Edgework.DVIPort:
                return "DVI-D ports";
            case Edgework.ParallelPort:
                return "Parallel ports";
            case Edgework.RJPort:
                return "RJ-45 ports";
            case Edgework.Indicators:
                return "indicators";
            case Edgework.LitIndicators:
                return "lit indicators";
            case Edgework.UnlitIndicators:
                return "unlit indicators";
            case Edgework.SerialDigitCount:
                return "digits in serial number";
            case Edgework.SerialDigitSum:
                return "sum of digits in serial number";
            case Edgework.SerialLetters:
                return "letters in serial number";
            case Edgework.SerialConsonants:
                return "consonants in serial number";
            case Edgework.SerialVowels:
                return "vowels in serial number";
            case Edgework.SerialPrimeCount:
                return "prime digits in serial number";
            case Edgework.SerialDigitalRoot:
                return "digital root of serial number";
            case Edgework.Modules:
                return "modules";
            case Edgework.NeedyModules:
                return "needy modules";
            case Edgework.NonNeedyModules:
                return "non-needy modules";
            case Edgework.SolvedModules:
                return "solved modules";
            case Edgework.UnSolvedModules:
                return "unsolved modules";
            case Edgework.Two:
                return "2";
            case Edgework.Four:
                return "4";
            case Edgework.Eight:
                return "8";
            default:
                throw new System.Exception(string.Format("Invalid edgework: {0}", edgework));
        }
    }
}
