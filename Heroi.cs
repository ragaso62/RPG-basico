class Heroi()
{
    public string Nome;
    public double Vida;
    public int Nivel;
    public string classe;
    public int magia;
    public int defesa;
    public int ataque;

    public void apresentar()
    {
        Console.WriteLine($"Sua classe é {classe}\nVida: {Vida}\nMagia: {magia}\nDefesa: {defesa}\nAtaque: {ataque}");
    }
    public void IniciarJogo()
    {
        Console.WriteLine("\nO jogo começou");
        Console.WriteLine("Você esta em uma floresta...");
        Console.WriteLine("1 - Andar\n 2 - Descansar");

        string opcao = Console.ReadLine();

        if (opcao == "1")
        {
            Console.WriteLine($"Você encontrou um inimigo");
        }
        else if (opcao == "2")
        {
            Console.WriteLine("Você descansou e recuperou vida.");
        }
    }
}