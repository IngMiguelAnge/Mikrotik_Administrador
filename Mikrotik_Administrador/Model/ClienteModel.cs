namespace Mikrotik_Administrador.Model
{
    public class ClienteModel
    {
        public int Id { get; set; }
        public string Negocio { get; set; }
        public string Titular { get; set; }
        public string Telefono1 { get; set; }
        public string Telefono2 { get; set; }
        public string Correo { get; set; }
        public string TitularAnterior { get; set; }
        public bool Estatus {  get; set; }
    }
}
