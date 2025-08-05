using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Markle_Tree
{
    class MerkleTree
    {
        public class Node
        {
            public string Hash { get; set; }
            public Node Left { get; set; }
            public Node Right { get; set; }
        }

        public static string ComputeHash(string data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public static Node BuildTree(List<string> dataBlocks)
        {
            List<Node> nodes = new List<Node>();

            // Cria nós folha
            foreach (var data in dataBlocks)
            {
                nodes.Add(new Node { Hash = ComputeHash(data) });
            }

            // Constrói a árvore
            while (nodes.Count > 1)
            {
                List<Node> newLevel = new List<Node>();

                for (int i = 0; i < nodes.Count; i += 2)
                {
                    Node left = nodes[i];
                    Node right = (i + 1 < nodes.Count) ? nodes[i + 1] : null;

                    string combinedHash = right != null
                        ? ComputeHash(left.Hash + right.Hash)
                        : ComputeHash(left.Hash);

                    newLevel.Add(new Node { Hash = combinedHash, Left = left, Right = right });
                }

                nodes = newLevel;
            }

            return nodes[0]; // Raiz da árvore
        }

        public static void Main(string[] args)
        {
            List<string> dataBlocks = new List<string>
        {
            "Bloco 1",
            "Bloco 2",
            "Bloco 3",
            "Bloco 4"
        };

            Node root = BuildTree(dataBlocks);

            Console.WriteLine("Raiz da Árvore de Merkle: " + root.Hash);
        }
    }
}
