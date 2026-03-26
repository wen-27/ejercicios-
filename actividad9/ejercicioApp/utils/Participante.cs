using System;

// Esta clase representa a un participante del sistema
public class Participante : IEquatable<Participante?>
{
    // Identificador único del participante
    public Guid Id { get; set; } = Guid.NewGuid();

    // Documento de identidad del participante
    public string Documento { get; set; } = string.Empty;

    // Nombre completo del participante
    public string NombreCompleto { get; set; } = string.Empty;

    // Email del participante
    public string Email { get; set; } = string.Empty;

    // Indica si el participante es VIP
    public bool EsVip { get; set; }

    // Constructor para inicializar un participante con sus datos
    public Participante(string documento, string nombreCompleto, string email, bool esVip = false)
    {
        Documento = documento?.Trim() ?? string.Empty; // Limpio espacios en blanco
        NombreCompleto = nombreCompleto?.Trim() ?? string.Empty;
        Email = NormalizarEmail(email) ?? string.Empty; // Normalizo el email a minúsculas
        EsVip = esVip;
    }

    // Función para normalizar emails (trim + minúsculas)
    public static string? NormalizarEmail(string? email)
        => email?.Trim().ToLowerInvariant();

    // Comparación de participantes: iguales si documento o email coinciden
    public bool Equals(Participante? other)
    {
        if (other is null) return false;

        bool mismoDoc = !string.IsNullOrWhiteSpace(Documento) &&
                        Documento == other.Documento;

        bool mismoEmail = !string.IsNullOrWhiteSpace(Email) &&
                          Email == other.Email;

        return mismoDoc || mismoEmail; // Igualdad si documento o email coinciden
    }

    // Sobrescribo Equals del objeto
    public override bool Equals(object? obj) => Equals(obj as Participante);

    // Sobrescribo GetHashCode para que los participantes puedan usarse en HashSet/Dictionary
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Documento.GetHashCode();
            hash = hash * 23 + Email.GetHashCode();
            return hash;
        }
    }
}