
//Startbegrüßung 
using System.Threading.Channels;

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
else if (choice1 == "B")
{
    Console.WriteLine();
    Console.WriteLine("Kurz ist es still. Dann hörst du plötzlich leise Schritt und ein metallisches Schleifen das langsam näher kommt");
    Console.WriteLine();
    Console.WriteLine("Du glaubst gerade die Umrisse einer Gestalt ausmachen zu können als plötzlich etwas auf dich zustürmt.");
    Console.WriteLine();
    Console.WriteLine("Du spürst einen stechenden Schmerz in deine Brust und spürst deine Lebenskraft schwinden");
    Console.WriteLine();
    Console.WriteLine("GAME OVER! Danke fürs mitspielen");
    Thread.Sleep(5000);
    return;
}
else //Umgang mit falscher Eingabe - vorläufig Programmende
{
    Console.WriteLine();
    Console.WriteLine("Kein unterstütztes Eingabeformat! Bitte probiere es erneut");
    Thread.Sleep(2500);
    return;
    
}

//Zwischenpart 1
Console.WriteLine();
Console.WriteLine("Nachdem du dich ein wenig umgeschaut hast stehst du leise auf und gehst zu Eingang des Kellerraums.");
Console.WriteLine();
Console.WriteLine("Am Türrahmen angekommen schaust du vorsichtig hinaus. Zu deiner linken erstreckt sich ein langer Gang mit mehreren Türen");
Console.WriteLine();
Console.WriteLine("Zu deiner rechten ist ein weiterer Raum. Aus dessen inneren hörst du ein leises Atmen. *Anscheinend bin ich nicht alleine hier*");
Console.WriteLine();
Console.WriteLine("Du gehst langsam einige Schritte in den Raum. Das Licht deiner Taschenlampe scheint auf den Rücken der an der Wand stehenden Person");
Console.WriteLine();
Console.WriteLine("Vom Kopf der Person hängen einige Haarbüschel herrab und sie ist ungewöhnlich groß. *Der ist bestimmt 2,5 Meter hoch. Was zur Hölle?*");
Console.WriteLine();
Console.WriteLine("In der linken Hand hält die Person einen langen Spitzen Gegenstand. Von diesem tropft etwas herab. *Oh Gott! Ist das Blut?*");
Console.WriteLine();
Console.WriteLine("*Ich sollte hier schleunigst verschwinden*");
Console.WriteLine();
Thread.Sleep(5000);

//Entscheidung 2
Console.WriteLine("Option A: Du drehst dich um und schleichst dich davon");
Console.WriteLine();
Console.WriteLine("Option B: Du behälst die Gestalt im Auge damit sie dir nicht folgt und gehst langsam rückwärts wieder aus dem Raum");
string choice2 = Console.ReadLine();

if (choice2 == "A")
{
    Console.WriteLine("Wieder an der Tür angekommen machst du dich auf den Weg den restlichen Gang zu erkunden");
    Console.WriteLine();
    Thread.Sleep(2000);
}
else if (choice2 == "B")
{
    Console.WriteLine("Beim Rückwärts gehen stolperst du über eine auf dem Boden liegende Flasche.");
    Console.WriteLine();
    Console.WriteLine("Du schlägst mit dem Kopf an der hinter dir liegenden Wand an und alles wird augenblicklich schwarz");
    Console.WriteLine();
    Console.WriteLine("Glückwunsch zum Loch im Kopf :)");
    Console.WriteLine();
    Console.WriteLine("GAME OVER!");
    Thread.Sleep(5000);
    return;
}
else //Umgang mit falscher Eingabe - vorläufig Programmende
{
    Console.WriteLine();
    Console.WriteLine("Kein unterstütztes Eingabeformat! Bitte probiere es erneut");
    Thread.Sleep(2500);
    return;

}

//Zwischenpart 2
Console.WriteLine("Im Gang sind weitere 5 Türen. 4 an den Seiten des Gangs und eine am Ende des Gangs. Die viert Türen an den Seiten scheinen verschloßen zu sein");
Console.WriteLine();
Console.WriteLine("Die Tür am Ende des Gangs lässt sich mit viel Anstrengung öffnen. Du schlüpfst durch den Spalt in der Tür");
Console.WriteLine();
Console.WriteLine("Die Tür fällt hinter dir wieder ins Schloss. Was auch immer in diesem Raum war sollte dir also nicht folgen...vorerst");
Console.WriteLine();
Console.WriteLine("Der Lichtkegel deine Lampe wandert durch einen großen Raum in dem viele Bänke und Tische stehen. Der Raum erinnert an eine Mensa");
Console.WriteLine();
Console.WriteLine("Du bemerkst ein Brummen aus Richtung der Küche");
Console.WriteLine();
Console.WriteLine("Außerdem fällt dir eine große Doppeltür am Ende des Raums auf über der ein schwach leuchtendes Notausgansschild hängt auf");
Console.WriteLine();
Thread.Sleep(3500);

//Entscheidung 3
Console.WriteLine("Option A: Du gehst zur Küche und durchsuchst diese. Vielleicht findest du ja etwas nützliches");
Console.WriteLine();
Console.WriteLine("Option B: Du gehst in Richtung der Doppeltür. Hauptsache raus hier");
Console.WriteLine();
Console.WriteLine("Option C: Du holst dein Handy aus deiner Tasche. Vielleicht steht ja etwas nützliches in deinen Notizen oder letzten Chats");
string choice3 = Console.ReadLine();

if(choice3 == "A")
{
    Console.WriteLine("In der Küche angekommen fängst du an die Schränke zu durchsuchen. Während du eine Schranktür öffnest klappert es über dir.");
    Console.WriteLine();
    Console.WriteLine("Du schaust nach oben und siehst wie dir ein Messerblock samt Inhalt entgegen fällt");
    Console.WriteLine();
    Console.WriteLine("GAME OVER");
    Thread.Sleep(3500);
    return;
}
else if(choice3 == "B")
{
    Console.WriteLine("Du schreitest zielgerichtet durch den Raum und durch die Doppeltür");
    Console.WriteLine();
    Console.WriteLine("Auf der anderen Seite begrüßt dich ein beißender Geruch. *Das riecht ja zum Umfallen. Was zur Hölle ist das*?");
    Console.WriteLine();
}
else if(choice3 == "C")
{
    Console.WriteLine("Du glücklicher - dein Handy hat sogar noch 20% Akku. Du fängst an deine Chats und Notizen zu durchsuchen.");
    Console.WriteLine();
    Console.WriteLine("Plötzlich bekommst du einen Anruf - wie ungünstig das dein Handy au volle Lautstärke gestellt ist");
    Console.WriteLine();
    Console.WriteLine("Schnell lehnst du den Anruf ab - aber anscheinden nicht schnell genug");
    Console.WriteLine();
    Console.WriteLine("Aus dem Gang hinter dir hörst du schwere Schritte die schnell näher kommen");
    Console.WriteLine();
    Console.WriteLine("Du hast dich gerade zur Tür umgedreht als diese auffliegt");
    Console.WriteLine();
    Console.WriteLine("Das letzte was du mitbekommst ist ein schrecklich entstelltes Gesicht und einen markerschütternden Schrei");
    Console.WriteLine();
    Console.WriteLine("GAME OVER");
    Thread.Sleep(5000);
    return;
}
else //Umgang mit falscher Eingabe - vorläufig Programmende
{
    Console.WriteLine();
    Console.WriteLine("Kein unterstütztes Eingabeformat! Bitte probiere es erneut");
    Thread.Sleep(2500);
    return;

}

