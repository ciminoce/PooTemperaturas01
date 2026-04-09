using PooTemperaturas01.Entidades;

namespace PooTemperaturas01.Servicios
{
    public class GestorDeTemperaturas
    {
        //private List<TemperaturaCelsius> _listaTemperaturas=new List<TemperaturaCelsius>();
        private List<TemperaturaCelsius> _listaTemperaturas;
        public GestorDeTemperaturas()
        {
            _listaTemperaturas = new List<TemperaturaCelsius>();
        }
        public void Agregar(TemperaturaCelsius temperatura)
        {
            _listaTemperaturas.Add(temperatura);
        }
        public List<TemperaturaCelsius> GetLista()
        {
            return _listaTemperaturas;
        }
        public bool HayDatos()
        {
            return _listaTemperaturas.Any();
        }
        public double GetMax() => _listaTemperaturas.Max(t => t.Valor);
        public double GetMin()=>_listaTemperaturas.Min(t => t.Valor);
        public double GetPromedio() => _listaTemperaturas.Average(t => t.Valor);

        public List<double> GetListaValoresMayoresPromedio()
        {
            var media = GetPromedio();
            return _listaTemperaturas.Select(t=> t.Valor).Where(t=>t>media).ToList();
        }

        public List<TemperaturaCelsius> GetMayoresPromedio()
        {
            return _listaTemperaturas.Where(t => t.Valor > GetPromedio()).ToList();
        }
        public List<TemperaturaCelsius> GetOrdenAsc()
        {
            return _listaTemperaturas.OrderBy(t=>t.Valor).ToList();
        }
        public List<TemperaturaCelsius> GetOrdenDesc()
        {
            return _listaTemperaturas.OrderByDescending(t=>t.Valor).ToList();   
        }

        public void Borrar(double tempBorrar)
        {
            if (_listaTemperaturas.Any(t => t.Valor == tempBorrar))
            {
                var tempEnLista=_listaTemperaturas.Find(t=> t.Valor==tempBorrar);
                _listaTemperaturas.Remove(tempEnLista!);
            }
        }
    }
}
