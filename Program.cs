using CelularPOO.Models;

Nokia nokia = new Nokia("123456", "Nokia Tijolão", "111111111", 64);
nokia.Ligar();
nokia.InstalarAplicativo("Snake");

Console.WriteLine("--------------------");

Iphone iphone = new Iphone("654321", "iPhone 14 Pro", "999999999", 256);
iphone.ReceberLigacao();
iphone.InstalarAplicativo("WhatsApp");
