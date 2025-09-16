
// Vaiabler, string
// Readöine, Writeline
// if-satser, jämförelse med == och !=
// */
// String Name = "Bowser";
// int hitpoints = 100 + 50 * 2;

// hitpoints = hitpoints + 100;
// hitpoints -= 150;

// Console.WriteLine(hitpoints);
// if (hitpoints < 200)
// {
//     Console.WriteLine("You're hit");
// } 

// int test = 5 / 2;
// Console.WriteLine(test);

int points = 0;
int hp = 30;

Console.WriteLine("""
       ____    ___  __   _  _   __  ___ 
  ___ / _  )  /  _)/  \ / )( \ /  \(_  \
 (___)\__ (   ) (_( O  )) \/ (( O  )_) (
        (__)  \___)\__/ \____/ \__/(___/
""");

Console.WriteLine($"Health: {hp}   Correct Answers: {points}");

Console.WriteLine("Host: Welcome one and all to the most thrilling game show ever! Guess that victim! I'm your host Murder Psychopath and our guest today is this little person tied up on the chair.");
Console.ReadLine();
Console.WriteLine("Host: As you all know, how this show works is that I'm going to ask our guest here a couple of questions, and they need to answer those questions.");
Console.ReadLine();
Console.WriteLine("Host: If they get it right then good for them, but if they get it wrong then they better hope their lucky as they need to play a game of Russian Roulette, except there is 5 bullets instead of one. Just to make it a bit more fun.");
Console.ReadLine();
Console.WriteLine("Host: Ready? Too bad! Let's begin!!!");
Console.ReadLine();
Console.WriteLine("Host: Question number 1, What colour is Pikachu?");
Console.WriteLine("Is it, A. Yellow | B. Brown | C. Red");
String answer1 = Console.ReadLine();
if (answer1 == "A" || answer1 == "a")
{
    points++;
    Console.WriteLine("Host: Lucky you! First question has been answered correctly, which means no bullets for you");
    Console.ReadLine();
}
else
{
    Console.WriteLine("Host: Well,that's too bad. Hey maybe You'll get Lucky?");
    Console.WriteLine("BANG!");
    Console.WriteLine($"Health: {hp -= 10}");
    Console.WriteLine("Host: Or not, unlucky you :D");
    Console.ReadLine();
}

// -----------------------------------------------

Console.WriteLine($"Health: {hp}   Correct Answers: {points}");

Console.WriteLine("Host: Moving on to the second question! What is the molecular formula of water?");
Console.WriteLine("Is it, A. 2 Oxygen, 1 Hydrogen | B. Di-Hydrogen Monoxide | C. 2 Hydrogen, 1 Nitrogen | D. 2 Oxygen, 1 Carbon | E. 2 Ogygen");
String answer2 = Console.ReadLine();
if (answer2 == "b" || answer2 == "B")
{
    points++;
    Console.WriteLine("Host: Correcterino! The answer is Di-Hydrogen Monoxide. Di- standing for 2, mono standing for 1. Di-hydorgen, 2 Hydrogen. Monoxide, 1 Oxygen. Di-Hydrogen Monoxide, in other word H2O also known as Water.");
    Console.ReadLine();
}
else
{
    Console.WriteLine("BANG!");
    hp -= 10;
    Console.WriteLine($"Health: {hp -= 10}");
    Console.WriteLine("Host: Oof, I thought getting it over with quickly would make it easier, Guess not :P. Did the increased amount of answers trip you up? Or was it the weird phrasing of H2O?");
    Console.ReadLine();
}

// -----------------------------------------------

Console.WriteLine($"Health: {hp}   Correct Answers: {points}");

Console.WriteLine("Host: Prepare Yourselves because we have now come to question three and it's time to turn up the heat!");
Console.ReadLine();
Console.WriteLine("Host: Question number 3, (5x/9)*((3/4)+(5/2))=1. Find X");
Console.WriteLine("Is it, A. X = 0.1 | B. X = 0.2 | C. X = 0.3 | D. X = 0.4 | E. X = 0.5 | F. X = 0.6 | G. X = 0.7 | H. X = 0.8 | I. X = 0.9 | J. X = 1 | K. X = 5");
String answer3 = Console.ReadLine();
if (answer3 == "e" || answer3 == "E")
{
    points++;
    Console.WriteLine("Host: Impressive! Or did you just get lucky? Whatever! I don't really care, in the end you said the right answer");
    Console.ReadLine();
}
else
{
    Console.WriteLine("Wrong!!! Although I never expted you to get it right in the first place ;P");
    Console.WriteLine("BANG!");
    hp -= 10;
    Console.WriteLine("I hope your face isn't hurting! Although considering that bullet went straight through your eye, it may very well hurt a lot");
    Console.ReadLine();
}

// -----------------------------------------------

Console.WriteLine($"Health: {hp}   Correct Answers: {points}");

if (hp == 0)
{
    Console.WriteLine("Host: Oh... well it seems our guest is dead... what an idiot to die in the first round, oh well! Come back next week where we will have a special Guest, and that may just be you!");
    Console.ReadLine();
    Console.WriteLine("Dead End.");

}
else if (hp == 30)
{
    Console.WriteLine("Host: Well, well, well, what a surprise this is! You've won! You survived AND you answered every question correctly! I suppose you deserve a prize! So go on through that door and claim your splendid prize!");
    Console.WriteLine("Press Enter to collect your Prize!");
    Console.ReadLine();
    Console.WriteLine("Before you could do anything a cage fell down on top of you before the floor beneath you collapsed and sent you falling onto a chair. Bindings quickly sprung around you, tying to the chair as a conveyer belt underneath the chair started up and drug you forward. As you looked up to your destination, all you could see was fire, saws and a whole lot of blood. Maybe you shouldn't have gotten your hopes up");
    Console.ReadLine();
    Console.WriteLine("'Prize' End");
}
else if (hp == 10)
{
    Console.WriteLine("Host:Wow! You survived! I can't believe it! Barely anyone ever survives past round 1! But you did! Now unforunately you didn't answer every question correctly so you won't be gettin a prize. Instead you get to move onto round 2!");
    Console.ReadLine();
    Console.WriteLine("The host quickly pulls out a knife and stabs you in the throat before, in a playful voice, saying");
    Console.WriteLine("Host: You lost!");
    Console.ReadLine();
    Console.WriteLine("Failure End");
}
else
{
     Console.WriteLine("Host:Wow! You survived! I can't believe it! Barely anyone ever survives past round 1! But you did! Now unforunately you didn't answer every question correctly so you won't be gettin a prize. Instead you get to move onto round 2!");
    Console.ReadLine();
    Console.WriteLine("The host quickly pulls out a knife and stabs you in the throat before, in a playful voice, saying");
    Console.WriteLine("Host: You lost!");
    Console.ReadLine();
    Console.WriteLine("But you weren't dead yet. You still had some life in you. You quickly grasped the knife embedded in your throat and pull it out before charging forward and stabbing the knife into the Host's gut. The host, surprised, stumbled backwards as he choked on his own blood. Suddenly the floor beneath him dropped as he fell ontp a chair on a conveyer belt and was transported away into whatever f*cked up torture machine he had set up. But you? You crawled your way to freedom, you were out and you saw police storming their way towards the building. Everything would be ok. You shut your eyes, for just a moment or maybe forever, the answer wasn't clear in the moment but the future would tell.");
    Console.ReadLine();
    Console.WriteLine("Survival End");
}


Console.ReadLine();