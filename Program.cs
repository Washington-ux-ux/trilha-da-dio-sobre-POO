using DesafioPOO.Models;

class Program
{
	static void Main(string[] args)
	{
		var nokia = new Nokia("11999990000", "Nokia 3310", "000111222333444", 32);
		var iphone = new Iphone("11988881111", "iPhone 13", "999888777666555", 128);

		Console.WriteLine("-- Teste Nokia --");
		Console.WriteLine($"Numero: {nokia.Numero}");
		Console.WriteLine($"Modelo: {nokia.Modelo}");
		nokia.Ligar();
		nokia.ReceberLigacao();
		nokia.InstalarAplicativo("Snake");

		Console.WriteLine();
		Console.WriteLine("-- Teste iPhone --");
		Console.WriteLine($"Numero: {iphone.Numero}");
		Console.WriteLine($"Modelo: {iphone.Modelo}");
		iphone.Ligar();
		iphone.ReceberLigacao();
		iphone.InstalarAplicativo("Instagram");
	}
}