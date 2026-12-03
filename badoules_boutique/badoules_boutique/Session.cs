namespace badoules_boutique
{
    /// <summary>
    /// Mémorise qui utilise l'application, pour adapter ce que chacun a le droit de voir
    /// </summary>
    public static class Session
    {
        public static bool EstConnecte { get; private set; }

        /// <summary>Seul l'administrateur voit les données personnelles des clients</summary>
        public static bool EstAdmin { get; private set; }

        public static void ouvrir(bool estAdmin)
        {
            EstConnecte = true;
            EstAdmin = estAdmin;
        }

        public static void fermer()
        {
            EstConnecte = false;
            EstAdmin = false;
        }
    }
}
