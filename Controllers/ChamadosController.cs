using Microsoft.AspNetCore.Mvc;
using HelpDeskMvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HelpDeskMvc.Controllers
{
    public class ChamadosController : Controller
    {
        // Lista corrigida simulando o banco de dados de Produtos/Estoque
        private static List<Chamado> chamados = new List<Chamado>
        {
            new Chamado
            {
                Id = 1,
                Titulo = "Teclado Mecânico",
                Descricao = "Teclado RGB Switch Blue",
                Preco = 250.00m,
                Quantidade = 15,
                Fornecedores = "Logtech Distribuidora",
                Categoria = "Periféricos",
                Status = "Disponível",
                DataAbertura = DateTime.Now
            },
            new Chamado
            {
                Id = 2,
                Titulo = "Mouse Gamer",
                Descricao = "Mouse 24000 DPI",
                Preco = 120.00m,
                Quantidade = 30,
                Fornecedores = "Logtech Distribuidora",
                Categoria = "Periféricos",
                Status = "Disponível",
                DataAbertura = DateTime.Now
            },
            new Chamado
            {
                Id = 3,
                Titulo = "Monitor 24 Pol",
                Descricao = "Monitor 144Hz IPS",
                Preco = 890.00m,
                Quantidade = 8,
                Fornecedores = "Logtech Distribuidora",
                Categoria = "Monitores",
                Status = "Poucas Unidades",
                DataAbertura = DateTime.Now
            }
        };

        public IActionResult Index()
        {
            return View(chamados);
        }

        public IActionResult Detalhes(int id)
        {
            var chamadoRecuperado = chamados.FirstOrDefault(c => c.Id == id);

            if (chamadoRecuperado == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Detalhes do Produto";
            return View(chamadoRecuperado);
        }
    }
}
