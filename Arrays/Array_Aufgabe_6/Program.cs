namespace Array_Aufgabe_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
        //Schreiben Sie ein Programm, das Duplikate aus einem Array entfernt und ein neues
        //Array ohne Duplikate erstellt.
       
            int[] array = { 7, 6, 3, 6, 5, 7, 2, 0 };

            int[] newarray = new int[array.Length];
            int count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                bool gefunden = false;
                             
                for (int j = 0; j < count; j++)
                {
                    if (array[i] == newarray[j])
                    {
                        gefunden = true;
                        break;
                    }
                }

               if (!gefunden)
                {
                    newarray[count] = array[i];
                    count++;
                }
            }

            Console.WriteLine("Original Array: " + string.Join(", ", array));

            Console.Write("Array ohne Duplikate: ");
            for (int i = 0; i < count; i++)
            {
                Console.Write(newarray[i] + " ");
            }



        }
    }
}
