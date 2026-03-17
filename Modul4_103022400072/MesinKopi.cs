using System;

public class MesinKopi
{
    private string kondisiSekarang = "OFF";

    public void ChangeState(string aksi)
    {
        if (kondisiSekarang == "OFF" && aksi == "POWER_ON")
        {
            kondisiSekarang = "STANDBY";
            Console.WriteLine("Mesin Off berubah menjadi Standby");
        }
        else if (kondisiSekarang == "STANDBY" && aksi == "START_BREW")
        {
            kondisiSekarang = "BREWING";
            Console.WriteLine("Mesin Standby berubah menjadi Brewing");
        }
        else if (kondisiSekarang == "BREWING" && aksi == "FINISH_BREW")
        {
            kondisiSekarang = "STANDBY";
            Console.WriteLine("Mesin Brewing berubah menjadi Standby");
        }
        else if (kondisiSekarang == "STANDBY" && aksi == "START_MAINTENANCE")
        {
            kondisiSekarang = "MAINTENANCE";
            Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
        }
        else if (kondisiSekarang == "MAINTENANCE" && aksi == "FINISH_MAINTENANCE")
        {
            kondisiSekarang = "STANDBY";
            Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
        }
        else if (kondisiSekarang == "STANDBY" && aksi == "POWER_OFF")
        {
            kondisiSekarang = "OFF";
            Console.WriteLine("Mesin Standby berubah menjadi Off");
        }
        else
        {
            Console.WriteLine("Perubahan state tidak valid");
        }
    }
}