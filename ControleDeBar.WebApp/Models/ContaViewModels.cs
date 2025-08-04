using ControleDeBar.Dominio.ModuloConta;
using System.ComponentModel.DataAnnotations;

namespace ControleDeBar.WebApp.Models
{
    public class CadastrarContaViewModel
    {
        [Range(1, 1000, ErrorMessage = "O campo \"Número\" precisa conter um valor entre 1 e 1000.")]
        public int Numero { get; set; }

        [Range(1, 1000, ErrorMessage = "O campo \"Capacidade de Lugares\" precisa conter um valor entre 1 e 1000.")]
        public int Capacidade { get; set; }

        public CadastrarContaViewModel()
        {
        }
    }

    public class EditarContaViewModel
    {
        public int Id { get; set; }

        [Range(1, 1000, ErrorMessage = "O campo \"Número\" precisa conter um valor entre 1 e 1000.")]
        public int Numero { get; set; }

        [Range(1, 1000, ErrorMessage = "O campo \"Capacidade de Lugares\" precisa conter um valor entre 1 e 1000.")]
        public int Capacidade { get; set; }

        public EditarContaViewModel() { }

        public EditarContaViewModel(int id, int numero, int capacidade)
        {
            Id = id;
            Numero = numero;
            Capacidade = capacidade;
        }
    }

    public class ExcluirContaViewModel
    {
        public int Id { get; set; }

        public int Numero { get; set; }

        public ExcluirContaViewModel() { }

        public ExcluirContaViewModel(int id, int numero)
        {
            Id = id;
            Numero = numero;
        }
    }

    public class VisualizarContasViewModel
    {
        public List<DetalhesContaViewModel> Registros { get; set; } = new List<DetalhesContaViewModel>();

        public VisualizarContasViewModel(List<Conta> Contas)
        {
            foreach (Conta m in Contas)
            {
                DetalhesContaViewModel detalhesVm = new DetalhesContaViewModel(
                    m.Id,
                    m.Numero,
                    m.Capacidade
                );

                Registros.Add(detalhesVm);
            }
        }
    }

    public class DetalhesContaViewModel
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidade { get; set; }

        public DetalhesContaViewModel(int id, int numero, int capacidade)
        {
            Id = id;
            Numero = numero;
            Capacidade = capacidade;
        }
    }
}
