namespace Cursmanager.Models
{
    public class AdminPanelViewModel
    {
        public IEnumerable<Aula> Aulas { get; set; }
        public IEnumerable<UsuarioViewModel> Usuarios { get; set; }
    }
}
