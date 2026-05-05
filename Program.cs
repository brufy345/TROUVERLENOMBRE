namespace TRO;

class Program
{
    static void Main(string[] args)
    {
        System.Console.WriteLine("entrez un nombre");
        int N= int.Parse(Console.ReadLine());
        int[] boutique= {12,23,43,65,8,0};
        bool trouve = false;
        
        for(int i = 0; i < boutique.Length; i++)
        {
            if( boutique[i] == N) 
            {
              trouve=true;
              System.Console.WriteLine($"le nombre est {N} et son index est {i}");
            }
            if ( trouve=false)
            {
                
                System.Console.WriteLine("y a pas frere");
            }
        }
    }
}
