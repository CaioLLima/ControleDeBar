using ControleDeBar.Dominio.ModuloConta;
using ControleDeBar.Infraestrutura.Arquivos.Compartilhado;
using ControleDeBar.Infraestrutura.Arquivos.ModuloConta;
using ControleDeBar.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeBar.WebApp.Controllers
{
    public class ContaController : Controller
    {
        private readonly RepositorioContaEmArquivo repositorioConta;

        public ContaController()
        {
            ContextoDados contextoDados = new ContextoDados(carregarDados: true);
            repositorioConta = new RepositorioContaEmArquivo(contextoDados);
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<Conta> contas = repositorioConta.SelecionarRegistros();

            VisualizarcontasViewModel visualizarVm = new VisualizarcontasViewModel(contas);

            return View(visualizarVm);
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            CadastrarContaViewModel cadastrarVm = new CadastrarContaViewModel();

            return View(cadastrarVm);
        }

        [HttpPost]
        public IActionResult Cadastrar(CadastrarContaViewModel cadastrarVm)
        {
            if (!ModelState.IsValid)
                return View(cadastrarVm);

            var entidade = new Conta(cadastrarVm.Nome, cadastrarVm.Cpf);

            repositorioConta.CadastrarRegistro(entidade);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var registro = repositorioConta.SelecionarRegistroPorId(id);

            EditarContaViewModel editarVm = new EditarContaViewModel(
                id,
                registro.Nome,
                registro.Cpf
            );

            return View(editarVm);
        }

        [HttpPost]
        public IActionResult Editar(EditarContaViewModel editarVm)
        {
            if (!ModelState.IsValid)
                return View(editarVm);

            var ContaEditado = new Conta(editarVm.Nome, editarVm.Cpf);

            repositorioConta.EditarRegistro(editarVm.Id, ContaEditado);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(int id)
        {
            var registro = repositorioConta.SelecionarRegistroPorId(id);

            ExcluirContaViewModel excluirVm = new ExcluirContaViewModel(
                id,
                registro.Nome
            );

            return View(excluirVm);
        }

        [HttpPost]
        public IActionResult Excluir(ExcluirContaViewModel excluirVm)
        {
            repositorioConta.ExcluirRegistro(excluirVm.Id);

            return RedirectToAction(nameof(Index));
        }
    }
}
