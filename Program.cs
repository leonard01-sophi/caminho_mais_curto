using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ESCOLHE_O_CAMINHO_MAIS_PERTO
{
    internal class Program
    {
        
           
        public static void MostrarMapa(PONTO[,] mapa, List<PONTO> rota, string[] mapaBase)
        {
            Console.WriteLine("\n--------------------");
            var rotaSet = new HashSet<PONTO>(rota);

            for (int y = 0; y < mapaBase.Length; y++)
            {
                string linha = "";
                for (int x = 0; x < mapaBase[0].Length; x++)
                {
                    var p = mapa[x, y];
                    char celulaBase = mapaBase[y][x];

                    if (celulaBase == 'i') linha += 'i';
                    else if (celulaBase == 'f') linha += 'f';
                    else if (celulaBase == '#') linha += '_';
                    else if (rotaSet.Contains(p)) linha += 'x';
                    else linha += ' ';
                }
                Console.WriteLine(linha);
            }
            Console.WriteLine("--------------------");
        }
        
        
        static void Main(string[] args)
        {
            var busca = new BUSCA(); 

            var mapa = busca.CriarMapa();
            var rota = busca.Buscar(mapa);

            if (rota.Count > 0)
            {
                Console.WriteLine("Rota encontrada:");
                MostrarMapa(mapa, rota, busca.mapaVis);
            }
            else
            {
                Console.WriteLine("Rota não existe.");
            }
        }
    }

}
