ConsoleKeyInfo[] opcao = new ConsoleKeyInfo[4];
ConsoleKeyInfo[] voltar = new ConsoleKeyInfo[3];

//LOOP PRINCIPAL
do
{
    Menu();
} while (opcao[0].Key != ConsoleKey.D4);
//---METODOS---
void Menu()
{
    Console.Clear();
    Console.WriteLine("==================================");
    Console.WriteLine("            NETFLIX               ");
    Console.WriteLine("==================================");
    Console.WriteLine("<CATEGORIAS>                      ");
    Console.WriteLine("1 - Filmes");
    Console.WriteLine("2 - Séries");
    Console.WriteLine("3 - Documentarios");
    Console.WriteLine("4 - Sair");
    Console.WriteLine("==================================");
    Console.WriteLine("Escolha uma opção: ");
    opcao[0] = Console.ReadKey();
    switch (opcao[0].Key)
    {
        case ConsoleKey.D1:
            Filmes();
            break;

        case ConsoleKey.D2:
            Series();
            break;

        case ConsoleKey.D3:
            Documentarios();
            break;

        case ConsoleKey.D4:
            Console.WriteLine("\nSaindo");
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}
//CATEGORIAS
void Documentarios()
{
    Console.Clear();
    Console.WriteLine("1 - Os Dinossauros");
    Console.WriteLine("2 - Natureza Discreta");
    Console.WriteLine("3 - A vida no nosso planeta");
    Console.WriteLine("==================================");
    Console.WriteLine("Escolha uma opção: ");
    opcao[1] = Console.ReadKey();
    switch (opcao[1].Key)
    {
        case ConsoleKey.D1:
            OsDinossauros();
            break;

        case ConsoleKey.D2:
            NaturezaDiscreta();
            break;

        case ConsoleKey.D3:
            VidaNaTerra();
            break;

        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }

    Console.WriteLine("Deseja continuar?");
    Console.WriteLine("1 - MENU");
    Console.WriteLine("2 - Voltar aos documentarios");
    voltar[0] = Console.ReadKey();
    switch (voltar[0].Key)
    {
        case ConsoleKey.D1:
            return;

        case ConsoleKey.D2:
            Documentarios();
            break;
        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }

}
void Series()
{
    Console.Clear();
    Console.WriteLine("1 - Death Love Robots");
    Console.WriteLine("2 - The Walking Dead");
    Console.WriteLine("3 - Black Mirror");
    Console.WriteLine("==================================");
    Console.WriteLine("Escolha uma opção: ");
    opcao[2] = Console.ReadKey();
    switch (opcao[2].Key)
    {
        case ConsoleKey.D1:
            DeathLoveRobots();
            break;

        case ConsoleKey.D2:
            TheWalkingDead();
            break;

        case ConsoleKey.D3:
            BlackMirror();
            break;

        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }
    Console.WriteLine("Deseja continuar?");
    Console.WriteLine("1 - MENU");
    Console.WriteLine("2 - Voltar as series");
    voltar[1] = Console.ReadKey();
    switch (voltar[1].Key)
    {
        case ConsoleKey.D1:
            return;

        case ConsoleKey.D2:
            Series();
            break;
        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }
}
void Filmes()
{
    Console.Clear();
    Console.WriteLine("1 - Godzilla Minus One");
    Console.WriteLine("2 - Vingadores:Ultimato");
    Console.WriteLine("3 - O Poderoso Chefão");
    Console.WriteLine("==================================");
    Console.WriteLine("Escolha uma opção: ");
    opcao[3] = Console.ReadKey();
    switch (opcao[3].Key)
    {
        case ConsoleKey.D1:
            GodzillaMinusOne();
            break;

        case ConsoleKey.D2:
            AvengerUltimato();
            break;

        case ConsoleKey.D3:
            PoderosoChefao();
            break;

        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }
    Console.WriteLine("Deseja continuar?");
    Console.WriteLine("1 - MENU");
    Console.WriteLine("2 - Voltar aos filmes");
    voltar[2] = Console.ReadKey();
    switch (voltar[2].Key)
    {
        case ConsoleKey.D1:
            return;

        case ConsoleKey.D2:
            Filmes();
            break;
        default:
            Console.WriteLine("\nOpção inválida");
            break;
    }
}
//METODOS DE DECUMENTARIOS
void OsDinossauros()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                               Os Dinossauros                            ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Dan Tapster");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Dos primeiros dinossauros aos últimos, a série examina seus 165 milhões de anos na Terra e as forças que moldaram sua evolução. ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Morgan Freeman");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 9/10");
    Console.WriteLine("---------------------------------------------------------------------------");

}
void NaturezaDiscreta()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                               Natureza Discreta                           ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Mike Colter");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Animaizinhos fascinantes lutam para sobreviver em um mundo quase invisível.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Mike Colter");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 5.5/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
void VidaNaTerra()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                               A vida no nosso planeta                     ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Dan Tapster");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Ao longo de milhões de anos, animais lutam para se alimentar, derrotar rivais e procurar abrigo. O planeta muda, e as feras são forçadas a evoluir para sobreviver na Terra. ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Morgan Freeman");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 7/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
//METODOS DOS FILMES
void GodzillaMinusOne()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                Godzilla Minus One                         ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Takashi Yamazaki");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: O Japão mal se recuperou da Segunda Guerra Mundial quando um perigo gigantesco emerge na costa de Tóquio. Koichi, um desertor traumatizado por seu primeiro confronto com Godzilla, vê isso como uma oportunidade de redimir sua conduta durante a guerra.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Minami Hamabe, Yûki Yamada, Munetaka Aoki, Hidetaka Yoshioka, Sakura Andô, Kuranosuke Sasaki, Michael Arias");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 9.1/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
void AvengerUltimato()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                 Vingadores:Ultimato                      ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Anthony Russo, Joe Russo");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Após Thanos eliminar metade das criaturas vivas, os Vingadores têm de lidar com a perda de amigos e entes queridos. Com Tony Stark vagando perdido no espaço sem água e comida, Steve Rogers e Natasha Romanov lideram a resistência contra o titã louco.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Robert Downey Jr,Scarlett Johansson, Chris Evans, Chris Hemsworth, Mark Ruffalo, Jeremy Renner, Brie Larson, Paul Rudd, Don Cheadle.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 10/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
void PoderosoChefao()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                 O Poderoso Chefão                        ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Francis Ford Coppola");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Uma família mafiosa luta para estabelecer sua supremacia nos Estados Unidos depois da Segunda Guerra Mundial. Uma tentativa de assassinato deixa o chefão Vito Corleone incapacitado e força os filhos Michael e Sonny a assumir os negócios.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco:Al Pacino, Marlon Brando, James Caan, Diane Keaton, Talia Shire, John Cazale.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 9/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
//METODOS DAS SERIES
void DeathLoveRobots()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                 Death Love Robots                        ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Alberto Mielgo, Tim Miller, Philip Gelatt");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Criaturas aterrorizantes, surpresas bizarras e humor ácido habitam e florescem de cada um dos vários universos únicos criados para essa coletânea de curtas de animação, em que cada episódio apresenta sua própria narrativa e estilo visual.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: N/A");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 8.5/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
void TheWalkingDead()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                 The Walking Dead                         ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Frank Darabont");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Baseado na história em quadrinhos escrita por Robert Kirkman, este drama potente e visceral retrata a vida nos Estados Unidos pós-apocalíptico. Um grupo de sobreviventes, liderado pelo policial Rick Grimes, segue viajando em busca de uma nova moradia segura e distante dos mortos-vivos. A pressão para permanecerem vivos e lutarem pela sobrevivência faz com que muitos do grupo sejam submetidos às mais profundas formas de crueldade humana. Rick acaba descobrindo que o tão assustador desespero pela subsistência pode ser ainda mais fatal do que os próprios mortos-vivos que os rodeiam.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco:Norman Reedus, Andrew Lincoln, Melissa McBride, Lauren Cohan, Jeffrey Dean Morgan, Danai Gurira.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 9.7/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}
void BlackMirror()
{
    Console.Clear();
    Console.WriteLine("---------------------------------------------------------------------------");
    Console.WriteLine("                                 Black Mirror                              ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Autor: Charlie Brooker.");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Sinopse: Contos de ficção científica que refletem o lado negro das telas e da tecnologia, mostrando que nem toda novidade traz só benefícios. ");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Elenco: Bryce Dallas Howard, Cristin Milioti, Jesse Plemons, Hayley Atwell");
    Console.WriteLine("                                                                           ");
    Console.WriteLine("Nota: 6/10");
    Console.WriteLine("---------------------------------------------------------------------------");
}