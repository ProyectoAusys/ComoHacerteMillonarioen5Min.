using System.Globalization;

public class GastoFijo : BindableObject
{
    private string _nombre;
    private string _montoTexto = "0";
    private decimal _monto;

    public int UsuarioID { get; set; }

    public string Nombre
    {
        get => _nombre;
        set
        {
            _nombre = value;
            OnPropertyChanged();
        }
    }

    public string MontoTexto
    {
        get => _montoTexto;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _montoTexto = "0";
                _monto = 0;
            }
            else if (
                decimal.TryParse(
                    value.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal montoParseado
                )
            )
            {
                // 🔒 BLOQUEO DE NEGATIVOS
                if (montoParseado < 0)
                    montoParseado = 0;

                _monto = montoParseado;
                _montoTexto = montoParseado.ToString("0.##", CultureInfo.InvariantCulture);
            }
            else
            {
                _montoTexto = "0";
                _monto = 0;
            }

            OnPropertyChanged(nameof(MontoTexto));
            OnPropertyChanged(nameof(Monto));
        }
    }

    public decimal Monto => _monto;
}
