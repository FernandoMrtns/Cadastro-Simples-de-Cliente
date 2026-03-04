namespace CadastroCliente
{
    public class Cliente
    {
        public int Id{ get; set;}
        public required string Nome{get; set;}
        public required string Email{get; set;}

        public override string ToString()
        {
            return $"ID: {Id} | Nome: {Nome} | Email: {Email}";
        }
    }
}