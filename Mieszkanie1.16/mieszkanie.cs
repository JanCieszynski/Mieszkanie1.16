using System;
using System.Collections.Generic;

class mieszkanie
{

	public string adres;
	public double powierzchnia;
	public int liczba_pokoi;
	public int pietro;
	public int rok_budowy;
	public double cena;
	public string opis;
	public List<string> zdjecia;
	public List<string> dostepneMedia;
	public List<string> umeblowanie;
	private bool tak; 
	public mieszkanie(string adres, double powierzchnia, int liczba_pokoi, int pietro, int rok_budowy,
					  double cena, string opis, List<string> zdjecia, List<string> dostepneMedia, List<string> umeblowanie)
	{
		this.adres = adres;
		this.powierzchnia = powierzchnia;
		this.liczba_pokoi = liczba_pokoi;
		this.pietro = pietro;
		this.rok_budowy = rok_budowy;
		this.cena = cena;
		this.opis = opis;
		this.zdjecia = zdjecia;
		this.dostepneMedia = dostepneMedia;
		this.umeblowanie = umeblowanie;
		this.tak = true;
	}
	public void KupMieszkanie()
	{
			tak = false;
			Console.WriteLine("Zakupiłeś mieszkanie: " + adres );
	}
	public void WynajmijMieszkanie()
	{
			tak = false;
			Console.WriteLine("Wynajołeś mieszkanie: " + adres);

	}

	public void ZobaczMieszkanie()
	{
		Console.WriteLine("Mieszkanie na " + adres + ": " + powierzchnia + " ^2 " + liczba_pokoi + " cena: " + cena);
		Console.WriteLine("Opis mieszkania: " + opis);
	}

	public void DodajOgloszenie()
	{
		Console.WriteLine("Dodano ogloszenie mieszkania " + adres);
	}
}