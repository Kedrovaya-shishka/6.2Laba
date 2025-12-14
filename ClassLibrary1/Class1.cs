namespace ClassLibrary1
{
    public class Class1
    {
        public static double prodPosUnder(double[,] mas)
        {
            double p = 1;
            bool ok = false;

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    if (i > j && mas[i, j] > 0)
                    {
                        p *= mas[i, j];
                        ok = true;
                    }
                }
            }
            if (ok == false)
                return 0;
            return p;
        }
    }
}
