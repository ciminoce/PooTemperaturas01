namespace PooTemperaturas01.Entidades
{
    public class TemperaturaCelsius
    {
        /*
         * Todos los atributos de las clases tienen que ser privados
         */
        private double _valor;
        //Propiedades para acceder a los atributos
        public double Valor
        { 
            get => _valor;
            set
            {
                if(value>=-10 && value <= 40)
                {
                    _valor=value;
                }
                else
                {
                    throw new ArgumentException("Valor fuera del rango permitido [-10,40]");
                }
            }
        }
        public double GetFahrenheit()
        {
            return 1.8 * Valor + 32;
        }
        public double GetReaumur() => Valor * 0.8;
        public override string ToString()
        {
            return $"{_valor:F1}ºC";
            
        }
        /*
* Métodos para acceder al atributo de la clase
*/
        //public void SetValor(double value)
        //{
        //    valor= value;
        //}
        //public double GetValor()
        //{
        //    return valor;
        //}
        /*
         * Constructor por defecto, es aquel que no recibe parámetros
         * y es provisto por .Net 
         * Se identifica por llamarse igual que la clase
         */
        //Este es el constructor por defecto
        public TemperaturaCelsius()
        {
            Valor = 0;
        }
        public TemperaturaCelsius(double valorIngresado)
        {
            Valor = valorIngresado;
        }
    }
}
