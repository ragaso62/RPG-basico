Mostro slime = new Mostro();
slime.Id = 1;
slime.Name = "Slime";
slime.Ataque = 1;
slime.Defesa = 1;
slime.Vida = 1;

Mostro goblin = new Mostro();
goblin.Id = 2;
goblin.Name = "Goblin";
goblin.Ataque = 3;
goblin.Defesa = 1;
goblin.Vida = 3;

Mostro morsego = new Mostro();
morsego.Id = 3;
morsego.Name = "Morsego";
morsego.Ataque = 2;
morsego.Defesa = 4;
morsego.Vida = 3;

Mostro esqueleto = new Mostro();
esqueleto.Id = 4;
esqueleto.Name = "Esqueleto";
esqueleto.Ataque = 5;
esqueleto.Defesa = 6;
esqueleto.Vida = 6;

Mostro aranha = new Mostro();
aranha.Id = 5;
aranha.Name = "Aranha";
aranha.Ataque = 3;
aranha.Defesa = 6;
aranha.Vida = 7;

Mostro zumbi = new Mostro();
zumbi.Id = 6;
zumbi.Name = "Zumbi";
zumbi.Ataque = 7;
zumbi.Defesa = 4;
zumbi.Vida = 7;

Mostro fantasma = new Mostro();
fantasma.Id = 7;
fantasma.Name = "Fantasma";
fantasma.Ataque = 8;
fantasma.Defesa = 6;
fantasma.Vida = 10;

Mostro rato = new Mostro();
rato.Id = 9;
rato.Name = "Rato";
rato.Ataque = 5;
rato.Defesa = 3;
rato.Vida = 5;

Mostro chefe = new Mostro();
chefe.Id = 10;
chefe.Name = "Cavaleiro Negro";
chefe.Ataque = 10;
chefe.Defesa = 10;
chefe.Vida = 10;



//skill
//mago
Skill bolaFogo = new Skill();
bolaFogo.Nome = "Bola de Fogo";
bolaFogo.Dano = 1;
bolaFogo.Mana = 2;
bolaFogo.efeitos = 2;

Skill raio = new Skill();
raio.Nome = "Trovão";
raio.Dano = 2;
raio.Mana = 2;
raio.efeitos = 3;


//gerreiro
Skill beserker = new Skill();
beserker.Nome = "Beserker";
beserker.efeitos = 5;
beserker.Dano = 2;

Skill escudo = new Skill();
escudo.Nome = "Escudo Divino";
escudo.defesa = 5;

//ladrão
Skill esquiva = new Skill();
esquiva.Nome = "Esquiva";
esquiva.efeitos = 3;

Skill furtividade = new Skill();
furtividade.Nome = "Furtividade";
furtividade.efeitos = 3;

Heroi mago = new Heroi();
mago.Vida = 100;
mago.magia = 10;
mago.defesa = 1;
mago.ataque = 1;
mago.classe = "Mago";

Heroi gerreiro = new Heroi();
gerreiro.Vida = 100;
gerreiro.magia = 8;
gerreiro.defesa = 5;
gerreiro.ataque = 5;
gerreiro.classe = "Guerreiro";

Heroi ladrao = new Heroi();
ladrao.Vida = 100;
ladrao.magia = 5;
ladrao.defesa = 4;
ladrao.ataque = 2;
ladrao.classe = "Ladrão";

Console.WriteLine("Bem vindo a iggdrazzil\nescolha uma das classes a seguir \n\n" +
    "Guerreiro\n ataque: 5\n defesa: 5\n skill: Escudo Divino e beserker\n\n" +
    "ladrão\n ataque: 2\n defesa: 3\n skill: Esquiva e Furtividade\n\n" +
    "mago\n ataque: 1\n defesa: 1\n magia: 10 \n skill: Bolsa de Fogo e Trovão\n");
Console.Write("Escolha sua classe:");
string escolha = Console.ReadLine();

Heroi player = null;
bool classeValida = true;

if (escolha.ToLower() == "guerreiro")
{
    player = gerreiro;
    gerreiro.apresentar();

} else if (escolha.ToLower() == "mago")
{
    player = mago;
    mago.apresentar();
}
else if (escolha.ToLower() == "ladrão")
{
    player = ladrao;
    ladrao.apresentar();
}else
{
    Console.WriteLine("perfil n encontrado.");
    classeValida = false;
}

List<Mostro> mostros = new List<Mostro>()
{
    slime, goblin, morsego, esqueleto, aranha, zumbi, fantasma, rato, chefe
};

if (classeValida)
{
    Random rand = new Random();
    while (player.Vida > 0)
    {
        int indice = rand.Next(mostros.Count);
        Mostro baseMonstro = mostros[indice];

        Mostro inimigo = new Mostro();
        inimigo.Name = baseMonstro.Name;
        inimigo.Ataque = baseMonstro.Ataque;
        inimigo.Defesa = baseMonstro.Defesa;
        inimigo.Vida = baseMonstro.Vida;

        Console.WriteLine($"Um {inimigo.Name} apareceu");

        while (inimigo.Vida > 0 && player.Vida > 0)
        {
            Console.WriteLine("\n 1- Atacar");
            Console.ReadLine();

            inimigo.Vida -= player.ataque;
            player.Vida -= inimigo.Ataque;

            Console.WriteLine($"Você causou {player.ataque} de dano");
            Console.WriteLine($"Você recebeu {inimigo.Ataque} de dano");

            Console.WriteLine($"Sua vida: {player.Vida}");
            Console.WriteLine($"Vida do inimigo: {inimigo.Vida}");
        }

        if (player.Vida >  0)
        {
            Console.WriteLine("Você venceu!");

        }
        
    }
Console.WriteLine("\n Você morreu... Fim de Jogo");
}
