using System;

namespace cadastro_de_veiculos.Models
{
    [Serializable]
    public class Veiculo
    {
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int AnoFabricacao { get; set; }
        public string Cor { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string TipoCombustivel { get; set; } = string.Empty;

        public Veiculo()
        {

        }

        public Veiculo(string placa, string marca, string modelo, int anoFabricacao, string cor, decimal preco, string tipoCombustivel)
        {
            Placa = placa?.ToUpper().Trim() ?? string.Empty;
            Marca = marca?.Trim() ?? string.Empty;
            Modelo = modelo?.Trim() ?? string.Empty;
            AnoFabricacao = anoFabricacao;
            Cor = cor?.Trim() ?? string.Empty;
            Preco = preco;
            TipoCombustivel = tipoCombustivel?.Trim() ?? string.Empty;
        }

        // Representação textual do objeto
        public override string ToString()
        {
            return $"{Placa} - {Marca} {Modelo} ({AnoFabricacao})";
        }
    }
}