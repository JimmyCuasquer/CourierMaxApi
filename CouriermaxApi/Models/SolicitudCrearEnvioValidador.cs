using FluentValidation;

namespace CouriermaxApi.Models
{
    public class SolicitudCrearEnvioValidador : AbstractValidator<SolicitudCrearEnvio>
    {
        public SolicitudCrearEnvioValidador()
        {
            RuleFor(x => x.NombreRemitente).NotEmpty().WithMessage("El nombre del remitente es obligatorio.");
            RuleFor(x => x.NombreDestinatario).NotEmpty().WithMessage("El nombre del destinatario es obligatorio.");
            RuleFor(x => x.DireccionRecogida).NotEmpty().WithMessage("La dirección de recogida no puede estar vacía.");
            RuleFor(x => x.DireccionEntrega).NotEmpty().WithMessage("La dirección de entrega no puede estar vacía.");

            // RN-04: Teléfono formato colombiano (10 dígitos, inicia con 3 o 6)
            RuleFor(x => x.TelefonoRemitente)
                .Matches(@"^(3|6)\d{9}$")
                .WithMessage("El teléfono del remitente debe tener 10 dígitos y comenzar con 3 o 6.");

            RuleFor(x => x.TelefonoDestinatario)
                .Matches(@"^(3|6)\d{9}$")
                .WithMessage("El teléfono del destinatario debe tener 10 dígitos y comenzar con 3 o 6.");

            // RN-04: Peso entre 0.1 kg y 100 kg
            RuleFor(x => x.PesoKg)
                .InclusiveBetween(0.1, 100.0)
                .WithMessage("El peso del envío debe mantenerse en el rango de 0.1 kg hasta 100 kg.");

            // RN-04: Dimensiones entre 1 cm y 200 cm por lado
            RuleFor(x => x.LargoCm).InclusiveBetween(1.0, 200.0).WithMessage("El largo debe estar entre 1 y 200 cm.");
            RuleFor(x => x.AnchoCm).InclusiveBetween(1.0, 200.0).WithMessage("El ancho debe estar entre 1 y 200 cm.");
            RuleFor(x => x.AltoCm).InclusiveBetween(1.0, 200.0).WithMessage("El alto debe estar entre 1 y 200 cm.");
        }
    }
}
