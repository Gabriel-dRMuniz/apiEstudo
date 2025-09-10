using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Pipelines;
using System.Linq;
using System.Threading.Tasks;
using _0809_AttAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _0809_AttAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        // //1
        // [HttpGet("HelloWorld")]
        // public IActionResult HelloWorld()
        // {
        //     string mensagem = $"Olá Mundo";
        //     return Ok(mensagem);
        // }
        // //2
        // [HttpGet("Apresentar/{nome}")]
        // public IActionResult Apresentar(string nome)
        // {
        //     string mensagem = $"Olá, meu nome é {nome}";
        //     return Ok(new { mensagem });
        // }
        // //3
        // [HttpGet("DataHora")]
        // public IActionResult DataHora()
        // {
        //     var obj = new
        //     {
        //         Data = DateTime.Now.ToLongDateString(),
        //         Hora = DateTime.Now.ToShortTimeString(),
        //     };
        //     return Ok(new { obj });
        // }
        // //4
        // [HttpGet("Idade/{nome}/{dataDeNascimento}")]
        // public IActionResult Apresentar(string nome, DateTime dataDeNascimento)
        // {
        //     int ano = DateTime.Now.Year - dataDeNascimento.Year;
        //     return Ok(new { idade = ano });
        // }
        // //1     




        [HttpGet("olaMundo")]
        public IActionResult OlaMundo()
        {
            string mensagem = "Olá mundo!";
            return Ok(new { mensagem });
        }



        // //2




        [HttpGet("DataEHora")]
        public IActionResult DataEHora()
        {
            var obj = new
            {
                Data = DateTime.Now.ToLongDateString(),
                Hora = DateTime.Now.ToShortTimeString(),
            };
            return Ok(obj);
        }



        // //3





        [HttpGet("Tabuada/{numero}")]
        public IActionResult Tabuada(int numero)
        {
            var resultados = new List<string>();
            for (int i = 0; i <= 10; i++)
            {
                string resultado = $"{numero}*{i}={numero * i}";
                resultados.Add(resultado);
            }
            return Ok(new { resultados });
        }



        // //4





        // private static List<Usuario> usuarios = new();
        // [HttpGet("BuscarrTodosUsu")]
        // public IActionResult Get() => Ok();
        // [HttpGet("UsuarioPrId/id")]
        // public IActionResult GetById(int id)
        // {
        //     var usuario = usuarios.FirstOrDefault(u => u.Id == id);
        //     return usuario is null ? NotFound("usuario não encontrado") : Ok(usuario);
        // }

        // [HttpPost("UsuarioAdd")]
        // public IActionResult Post([FromBody] Usuario novoUsuario)
        // {
        //     novoUsuario.Id = usuarios.Count + 1;
        //     usuarios.Add(novoUsuario);
        //     return CreatedAtAction(nameof(GetById), new { id = novoUsuario.Id }, novoUsuario);
        // }

        // [HttpDelete("UsuarioRmv/{id}")]
        // public IActionResult Delete(int id)
        // {
        //     var usuario = usuarios.FirstOrDefault(u => u.Id == id);
        //     if (usuario is null)
        //         return NotFound("Usuário não encontrado");

        //     usuarios.Remove(usuario);
        //     return NoContent();
        // }



        // //5





        [HttpGet("Converter/Celsius/{valor}")]
        public IActionResult Converter(int valor)
        {
            string fahrenheit = $"{valor * 9 / 5 + 32} °F";
            string Kelvin = $"{valor + 273.15} K";
            return Ok(new { fahrenheit, Kelvin });
        }




        // //6

        [HttpGet("Calculadora/{a}/{b}")]
        public IActionResult Calculadora([FromQuery] double a, [FromQuery] double b)
        {
            var resultado = new
            {
                Soma = a + b,
                Subtracao = a - b,
                Divisao = a / b,
                Multiplicacao = a * b
            };
            return Ok(resultado);
        }

        //7





        //8

        private List<Produto> produtos = new();

        [HttpGet("Listar")]
        public IActionResult Get() => Ok(produtos);

        [HttpGet("Filtro/{id}")]
        public IActionResult Filtro(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto != null && produto.Preco >= 50 && produto.Preco <= 200)
            {
                return Ok(produto);
            }
            else
            {
                return NotFound("Produto não encontrado ou preço inválido.");
            }

        }

        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            return produto is null ? NotFound("Produto não encontrado") : Ok(produto);
        }

        [HttpPost("Adicionar")]
        public IActionResult Post([FromBody] Produto novoProduto)
        {
            novoProduto.Id = produtos.Count + 1;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(GetById), new { id = novoProduto.Id }, novoProduto);
        }



        //9
        [HttpPost("login")]
        public IActionResult Login([FromBody] Login login)
        {
            if (login.Usuario == "admin" && login.senha == "123")
            {
                var token = "abc123";
                return Ok(new { token });
            }
            else
            {
                return Unauthorized(new { error = "Unauthorized" }); 
            }

        }
    }
}