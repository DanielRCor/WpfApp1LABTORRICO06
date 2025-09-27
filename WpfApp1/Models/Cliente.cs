using System.ComponentModel;

namespace WpfApp1.Models
{
    public class Cliente : INotifyPropertyChanged
    {
        private string _idCliente;
        private string _nombreCompañía;
        private string _nombreContacto;
        private string _cargoContacto;
        private string _direccion;
        private string _ciudad;
        private string _region;
        private string _codPostal;
        private string _pais;
        private string _telefono;
        private string _fax;

        public string IdCliente
        {
            get => _idCliente;
            set
            {
                _idCliente = value;
                OnPropertyChanged(nameof(IdCliente));
            }
        }

        public string NombreCompañía
        {
            get => _nombreCompañía;
            set
            {
                _nombreCompañía = value;
                OnPropertyChanged(nameof(NombreCompañía));
            }
        }

        public string NombreContacto
        {
            get => _nombreContacto;
            set
            {
                _nombreContacto = value;
                OnPropertyChanged(nameof(NombreContacto));
            }
        }

        public string CargoContacto
        {
            get => _cargoContacto;
            set
            {
                _cargoContacto = value;
                OnPropertyChanged(nameof(CargoContacto));
            }
        }

        public string Direccion
        {
            get => _direccion;
            set
            {
                _direccion = value;
                OnPropertyChanged(nameof(Direccion));
            }
        }

        public string Ciudad
        {
            get => _ciudad;
            set
            {
                _ciudad = value;
                OnPropertyChanged(nameof(Ciudad));
            }
        }

        public string Region
        {
            get => _region;
            set
            {
                _region = value;
                OnPropertyChanged(nameof(Region));
            }
        }

        public string CodPostal
        {
            get => _codPostal;
            set
            {
                _codPostal = value;
                OnPropertyChanged(nameof(CodPostal));
            }
        }

        public string Pais
        {
            get => _pais;
            set
            {
                _pais = value;
                OnPropertyChanged(nameof(Pais));
            }
        }

        public string Telefono
        {
            get => _telefono;
            set
            {
                _telefono = value;
                OnPropertyChanged(nameof(Telefono));
            }
        }

        public string Fax
        {
            get => _fax;
            set
            {
                _fax = value;
                OnPropertyChanged(nameof(Fax));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}