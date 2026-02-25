namespace Cursmanager.Models.ViewModels
{
    public class AdminPanelViewModel
    {
        public IEnumerable<Aula> Aulas { get; set; }
        public IEnumerable<UsuarioViewModel> Usuarios { get; set; }
    }
}
