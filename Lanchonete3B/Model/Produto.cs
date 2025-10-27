using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Json; 
using System.Threading.Tasks;
using System.Text.Json;

namespace StreetStyle.Model
{
    public class Produto
    {
       
            private int id;
            private string nome;
            private string descricao;
            private decimal preco;
            private int ativo;
            private string imagem;

            public int Id { get => id; set => id = value; }
            public string Nome { get => nome; set => nome = value; }
            public string Descricao { get => descricao; set => descricao = value; }
            public decimal Preco { get => preco; set => preco = value; }
            public int Ativo { get => ativo; set => ativo = value; }
            public string Imagem { get => imagem; set => imagem = value; } // nome do arquivo local
        }
    }



    