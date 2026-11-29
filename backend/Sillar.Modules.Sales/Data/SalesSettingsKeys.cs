namespace Sillar.Modules.Sales.Data;

/// <summary>Claves históricas; la configuración vigente vive en sales.checkout_settings.</summary>
public static class SalesSettingsKeys
{
    /// <summary>Compatibilidad de código histórico; el numerador vigente no la consulta.</summary>
    public const string OrderSeriesLabel = "sales.order_series_label";
    /// <summary>Identificador histórico del plazo, conservado para diagnóstico de pruebas.</summary>
    public const string PaymentDueHours = "sales.payment_due_hours";
    public const int PaymentDueHoursDefault = 48;
}
