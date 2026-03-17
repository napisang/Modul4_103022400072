KodePaket kp = new KodePaket();
Console.WriteLine("KODE PAKET");
Console.WriteLine("Basic: " + kp.getKodePaket("Basic"));
Console.WriteLine(" Standard: " + kp.getKodePaket("Standard"));
Console.WriteLine(" Premium: " + kp.getKodePaket("Premium"));
Console.WriteLine(" Unlimited: " + kp.getKodePaket("Unlimited"));
Console.WriteLine(" Gaming: " + kp.getKodePaket("Gaming"));
Console.WriteLine(" Streaming: " + kp.getKodePaket("Streaming"));
Console.WriteLine(" Family: " + kp.getKodePaket("Family"));
Console.WriteLine(" Business: " + kp.getKodePaket("Business"));
Console.WriteLine(" Student: " + kp.getKodePaket("Student"));
Console.WriteLine(" Traveler: " + kp.getKodePaket("Traveler"));

Console.WriteLine();

Console.WriteLine("MESIN KOPI");
MesinKopi mesin = new MesinKopi();
mesin.ChangeState("POWER_ON");
mesin.ChangeState("START_BREW");
mesin.ChangeState("FINISH_BREW");
mesin.ChangeState("START_MAINTENANCE");
mesin.ChangeState("FINISH_MAINTENANCE");
mesin.ChangeState("POWER_OFF");
mesin.ChangeState("START_BREW");