using System.Collections.Generic;

public class KodePaket
{
    public string getKodePaket(string namaPaket)
    {
        var table = new Dictionary<string, string>
        {
            {"Basic", "P201" },
            {"Standard", "P202" },
            {"Premium", "P203" },
            {"Unlimited", "P204" },
            {"Gaming", "P205" },
            {"Streaming", "P206" },
            {"Family", "P207" },
            {"Business", "P208" },
            {"Student", "P209" },
            {"Traveler", "P210" },

        };
        if (table.ContainsKey(namaPaket))
            return table[namaPaket];
        else
            return "Paket tidak ditemukan";
        
    }
}

namespace Modul4_103022400072
{
    internal class KodePaket
    {
    }
}
