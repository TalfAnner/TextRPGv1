
//Startbegrüßung 
Console.Write("Willkommen zu meinem Text-RPG. Bitte gib nun deinen Namen ein: ");
string username = Console.ReadLine();
Console.WriteLine();
Console.WriteLine("Bitte wähle alle Entscheidungen indem du entweder A oder B in die Konsole eingiebst.");
Console.WriteLine("* = Gedankengespräch. ~ = Ausgesprochenes");
Console.WriteLine("Willkommen {0} , dies ist mein erster eigener Code - ich hoffe es gefällt dir.", username);
Thread.Sleep(4000);

//Einleitung
Console.WriteLine();
Console.WriteLine("Nun beginnt unsere kleine Geschichte");
Console.WriteLine();
Console.WriteLine("Du erwachst in einem dunklen Raum. Um dich herum ist es dunkel und kalt.");
Console.WriteLine("Du fragst dich wie du hierher gekommen bist, wo du doch eben noch ein deinem warmen Bett eingeschlafen bist");
Console.WriteLine();
Thread.Sleep(4000);

//1.Entscheidung
Console.WriteLine("*Ich muss raufinden wo ich bin*");
Console.WriteLine("*Sollte ich mich besser vortasten oder rufen? Vielleicht hört mich ja jemand*");
Console.WriteLine();
Console.WriteLine("Option A: Du tastest vorsichtig um dich herrum");
Console.WriteLine();
Console.WriteLine("Option B: Du rufst ~Hallo? Ist da jemand? Ich kann nichts sehen~");
string choice1 = Console.ReadLine();

if (choice1 == "A")
{
    Console.WriteLine();
    Console.WriteLine("Der Boden fühlt sich kalt an. Rechts neben dir fühlst du etwas das sich wie eine Taschenlampe anfühlt");
    Console.WriteLine();
    Console.WriteLine("Du schaltest die Lampe ein und siehst das du in deinem alten Kellerraum bist. Mit Ausnahme von dir ist der Keller völlig leer");
    Thread.Sleep(4000);
}
else
{
    Console.WriteLine();
    Console.WriteLine("Kurz ist es still. Dann hörst du plötzlich leise Schritt und ein metallisches Schleifen das langsam näher kommt");
    Console.WriteLine();
    Console.WriteLine("Du glaubst gerade die Umrisse einer Gestalt ausmachen zu können als plötzlich etwas auf dich zustürmt.");
    Console.WriteLine();
    Console.WriteLine("Du spürst einen stechenden Schmerz in deine Brust und spürst deine Lebenskraft schwinden");
    Console.WriteLine();
    Console.WriteLine("GAME OVER! Danke fürs mitspielen");
}

//Zwischenpart 1
Console.WriteLine();
Console.WriteLine("Nachdem du dich ein wenig umgeschaut hast stehst du leise auf und gehst zu Eingang des Kellerraums.");
Console.WriteLine();
Console.WriteLine("Am Türrahmen angekommen schaust du vorsichtig hinaus. Zu deiner linken erstreckt sich ein langer Gang mit mehreren Türen");
Console.WriteLine();
Console.WriteLine("Zu deiner rechten ist ein weiterer Raum. Aus dessen inneren hörst du ein leises Atmen. *Anscheinend bin ich nicht alleine hier*");
Console.WriteLine();

