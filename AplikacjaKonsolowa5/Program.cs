

class Program
{
    static int[] tab = new int[10];
    static void Main(string[] args)
    {
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write("Podaj " + (i+1) + " Liczbe");
            tab[i] = Convert.ToInt32(Console.ReadLine());
        }
        Sort(tab);
        for (int i = 0; i < tab.Length; i++)
        {
            Console.Write(tab[i] + " ");
        }
    }

    /********************************************************
    * nazwa funkcji: Sort
    * parametry wejściowe: tab - tablica liczb całkowitych do posortowania
    * wartość zwracana: brak – metoda sortuje tablicę rosnąco
    * autor: Maciej Pawelczik
    * ****************************************************/
    static void Sort(int[] tab)
    {
        int n = tab.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
               if( higher(tab[j], tab[j + 1]))
                {
                    int temp = tab[j];
                    tab[j] = tab[j + 1];
                    tab[j + 1] = temp;

                }
               
            }
        }
        
    }
    /********************************************************
    * nazwa funkcji: higher
    * parametry wejściowe: a - pierwsza liczba, b - druga liczba
    * wartość zwracana: true, gdy pierwsza liczba jest mniejsza od drugiej
    * autor: Jakub Kryszewski
    * ****************************************************/
    static bool higher(int a, int b)
    {
        if (a < b)
        {
            return true;
            
           
        }
        return false;

    }
}
