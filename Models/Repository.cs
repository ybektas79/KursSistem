namespace KursSistem.Models
{
    public static class Repository
    {
        private static List<Aday> uygulama =new();
        public static IEnumerable<Aday> Uygulama => uygulama;
        public static void Ekle(Aday aday)
        {
            uygulama.Add(aday);
        } 

    }

}