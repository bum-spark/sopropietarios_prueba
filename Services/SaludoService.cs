namespace MiApi;

public class SaludoService: ISaludoService
{
    public string Saludar(string nombre)
    {
        return $"Hola, {nombre}, saludo desde el servicio inyectado";
    }
}
