class Program
{
	static void Main(string[] args)
	{
		List<string> zdjecia = new List<string> { "salon.jpg", "kuchnia.jpg", "toaleta.jpg" };
		List<string> media = new List<string> { "woda", "prad", "gaz", "internet" };
		List<string> meble = new List<string> { "lozko", "wersalka", "stol", "kanapa" };
		mieszkanie mieszkanie1 = new mieszkanie("Cebertowciza 14 Gdansk",45,3,4,1990,740000,"Mieszkanie w dzielnicy gdansk chelm",zdjecia,media,meble);
		mieszkanie1.ZobaczMieszkanie();
		mieszkanie1.DodajOgloszenie();
		mieszkanie1.WynajmijMieszkanie();
		mieszkanie1.KupMieszkanie(); 
	}
}