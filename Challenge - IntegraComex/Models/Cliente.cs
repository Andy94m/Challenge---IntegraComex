using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Challenge___IntegraComex.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El CUIT es obligatorio")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "El CUIT debe tener 11 digitos")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "El CUIT debe contener solo numeros")]
        public string Cuit { get; set; }

        [Display(Name = "Razón Social")]
        [StringLength(200)]
        public string RazonSocial { get; set; }

        [Required(ErrorMessage = "El telefono es obligatorio.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono debe contener solo numeros")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(200, ErrorMessage = "La dirección no puede superar 200 caracteres")]
        public string Direccion { get; set; }

        //[Display(Name = "Activo")]
        public bool Activo { get; set; }

    }
}