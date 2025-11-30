using CommunityToolkit.Mvvm.ComponentModel;
using ExampleWPF.Models.Entities.VisibleModels;
using ExampleWPF.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace ExampleWPF.Models.ViewModels
{
    public partial class BuscadorViewModel : ObservableRecipient
    {
        private List<LibroVisible> _librosOriginales = new();
        [ObservableProperty]
        public ObservableCollection<LibroVisible> librosList = new();
        private readonly LibrosRepository _librosRepository;
        [ObservableProperty]
        public string? palabraClave;
        private readonly DispatcherTimer _debounceBuscador;
        public BuscadorViewModel()
        {
            LibrosList = new();
            _librosRepository = App.ServiceProvider.GetRequiredService<LibrosRepository>();
            _ = LoadLibros();

            _debounceBuscador = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            _debounceBuscador.Tick += BuscadorDebouncer;
        }

        private void BuscadorDebouncer(object? sender, EventArgs e)
        {
            _debounceBuscador.Stop();
            var newValue = _debounceBuscador.Tag as string;

            if (LibrosList != null)
            {
                LibrosList.Clear();
                var filtrados = string.IsNullOrWhiteSpace(newValue)
                    ? _librosOriginales
                    : _librosOriginales.Where(x =>
                        x.Nombre.Contains(newValue, StringComparison.OrdinalIgnoreCase) ||
                        x.AutorNombre.Contains(newValue, StringComparison.OrdinalIgnoreCase) ||
                        x.FechaPublicacion.ToString("dd/MM/yyyy").Contains(newValue, StringComparison.OrdinalIgnoreCase));

                foreach (var libro in filtrados!)
                    LibrosList.Add(libro);
            }
        }
        public async Task LoadLibros()
        {
            var libros = await _librosRepository.GetAllLibros();
            _librosOriginales = libros.Select(x => new LibroVisible
            {
                Id = x.Id,
                AutorNombre = x.IdAutorNavigation.Nombre,
                FechaPublicacion = x.FechaPublicacion,
                Nombre = x.Nombre
            }).ToList();

            LibrosList = new ObservableCollection<LibroVisible>(_librosOriginales);
        }


        partial void OnPalabraClaveChanged(string? oldValue, string? newValue)
        {

            _debounceBuscador.Stop();
            _debounceBuscador.Tag = newValue;
            _debounceBuscador.Start();

        }
    }
}
