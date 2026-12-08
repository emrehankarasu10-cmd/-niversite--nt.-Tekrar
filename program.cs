using System;
class UFUK
{
    static void Main(string[] args)
    {
        int [,] dizi = {{12, 8, 9, 6 }, {5,3,9,-4}, {4,7,8,-11}};
        int mint = dizi[0,0];
        for (int i = 0; i < dizi.GetLength(0); i++)
        {
            for (int j = 0; j < dizi.GetLength(1); j++)
            {
                if (dizi[i,j] < min)
                {
                    mint = dizi[i,j];
                }
            }
        }
    }
}