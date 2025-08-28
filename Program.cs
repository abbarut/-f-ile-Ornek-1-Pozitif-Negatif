namespace İf_ile_Ornek_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Kullanıcıdan bir sayı alın ve girdiği sayının pozitif, negatif veya sıfır olduğunu belirleyen programı yazınız..

            Console.Write("Bir Sayı Giriniz: ");
            int sayi = Convert.ToInt32(Console.ReadLine());

            if (sayi > 0)
            {
                Console.WriteLine("Girdiğiniz sayı Pozitiftir");
            }
            else if (sayi < 0)
            {
                Console.WriteLine("Girdiğiniz Sayı Negatiftir");
            }

            else
            {
                Console.WriteLine("Girdiğiniz Sayı Sıfırdır");

                Console.Read();
            }
        }
    }
}
