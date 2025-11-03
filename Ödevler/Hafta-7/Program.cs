using System;

class Program
{
    static void Main()
    {
        Console.Write("N girin : ");
        int n = Convert.ToInt32(Console.ReadLine());
        int[,] matris = new int[n, n];
        Random rastgele = new Random();

        for (int i = 0; i < matris.GetLength(0); i++)
        {
            for (int j = 0; j < matris.GetLength(1); j++)
            {
                matris[i, j] = rastgele.Next(-9, 10);
            }
        }

        Console.WriteLine("Oluşturulan dizi : ");
        for (int i = 0; i < matris.GetLength(0); i++)
        {
            Console.Write("[ ");
            for (int j = 0; j < matris.GetLength(1); j++)
            {
                Console.Write(matris[i, j] + " ");
            }
            Console.WriteLine("]");
        }

        //Asal köşegen toplamları
        int koseToplam = 0;
        for(int i = 0;i < n;i++)
        {
            koseToplam += matris[i, i];
        }
        Console.WriteLine("Ana köşegen toplamı : " + koseToplam);

        //Yardımcı köşegen çarpımı
        int koseCarpim = 1;
        for (int k = n-1; 0 <= k;k--)
        {
            koseCarpim *= matris[k, k];
        }

        Console.WriteLine("Yardımcı köşegen çarğımı :" + koseCarpim);

        //NEGATİF SAYI BULMA
        int negatifSayac = 0;
        for (int i = 0; i < matris.GetLength(0); i++)
        {
            for (int j = 0; j < matris.GetLength(1); j++)
            {
                if (matris[i, j] < 0)
                {
                    negatifSayac++;
                }
            }
        }
        Console.WriteLine("Negatif sayı adeti : " + negatifSayac);

        //Asalsayı adeti
        int asalToplam = 0;
        int asalAdet = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                int sayi = matris[i, j];

                if (sayi > 1) 
                {
                    int bolenSayisi = 0;

                    for (int k = 1; k <= sayi; k++)
                    {
                        if (sayi % k == 0)
                            bolenSayisi++;
                    }

                    if (bolenSayisi == 2) // Asal mı?
                    {
                        asalToplam += sayi;
                        asalAdet++;
                    }
                }
            }
        }

        if (asalAdet > 0)
            Console.WriteLine("Asal sayıların ortalaması: " + (double)asalToplam / asalAdet);
        else
            Console.WriteLine("Asal sayı yok.");

        //90 derece döndürme
        int[,] yeniMatris = new int[n, n];
        for (int i = 0; i < n;i++)
        {
            for(int j = 0; j < n;j++)
            {
                yeniMatris[j, n - 1 - i] = matris[i, j];
            }
        }

        Console.WriteLine("Saat yönünde 90 derece döndürülmüş hali:");

        for (int i = 0; i < n; i++)          
        {
            Console.Write("[ ");
            for (int j = 0; j < n; j++)      
            {
                Console.Write(yeniMatris[i, j] + " ");
            }
            Console.WriteLine("]");
        }


    }
}
