namespace BibliotecaAPIN2
{
    // Transient
    public class ServicioTrnasient
    {
        private readonly Guid _id;
        public ServicioTrnasient()
        {
            _id = Guid.NewGuid(); // Genera un nuevo Guid cada vez que se crea una instancia de ServicioTrnasient
        }

        public Guid ObtenerGuid => _id;
        // Guid: Es un string aleatorio de 36 caracteres que se utiliza para identificar de manera única un objeto o entidad. Es comúnmente utilizado en bases de datos y sistemas distribuidos para garantizar la unicidad de los identificadores.

    }

    // Scoped

    public class ServicioScoped
    {
        private readonly Guid _id;
        public ServicioScoped()
        {
            _id = Guid.NewGuid(); // Genera un nuevo Guid cada vez que se crea una instancia de ServicioTrnasient
        }

        public Guid ObtenerGuid => _id;
        // Guid: Es un string aleatorio de 36 caracteres que se utiliza para identificar de manera única un objeto o entidad. Es comúnmente utilizado en bases de datos y sistemas distribuidos para garantizar la unicidad de los identificadores.

    }

    // Singleton
    public class ServicioSingleton
    {
        private readonly Guid _id;
        public ServicioSingleton()
        {
            _id = Guid.NewGuid(); // Genera un nuevo Guid cada vez que se crea una instancia de ServicioTrnasient
        }

        public Guid ObtenerGuid => _id;
        // Guid: Es un string aleatorio de 36 caracteres que se utiliza para identificar de manera única un objeto o entidad. Es comúnmente utilizado en bases de datos y sistemas distribuidos para garantizar la unicidad de los identificadores.

    }


}
