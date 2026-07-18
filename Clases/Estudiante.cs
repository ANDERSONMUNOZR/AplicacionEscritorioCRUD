using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionesEscritorioCRUD.Clases
{
    public class Estudiante
    {
        private string cedula; //caja de texto
        private string nombres; //caja de texto
        private string apellidos; //caja de texto
        private DateTime fechaNacimiento; //datetimepicker
        private string sexo; //radiobutton
        private string estado_civil; //dropdown
        private Boolean es_becado; //checkbox
        private string direccion;//caja de texto
        private string carrera; //dropdown
        private decimal costo_pension; //caja de texto
        private int semestre;//dropdown

        public Estudiante(string cedula, string nombres, string apellidos, DateTime fechaNacimiento, string sexo, string estado_civil, bool es_becado, string direccion, string carrera, decimal costo_pension, int semestre)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.estado_civil = estado_civil;
            this.es_becado = es_becado;
            this.direccion = direccion;
            this.carrera = carrera;
            this.costo_pension = costo_pension;
            this.semestre = semestre;
        }

        public void actualizar(string nombres, string apellidos, DateTime fechaNacimiento, string sexo, string estado_civil, bool es_becado, string direccion, string carrera, decimal costo_pension, int semestre)
        {
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.estado_civil = estado_civil;
            this.es_becado = es_becado;
            this.direccion = direccion;
            this.carrera = carrera;
            this.costo_pension = costo_pension;
            this.semestre = semestre;
        }

        [Key]
        public string Cedula { get => cedula; }
        [MaxLength(100)]
        public string Nombres { get => nombres; }

        [MaxLength(100)]
        public string Apellidos { get => apellidos; }
        public DateTime FechaNacimiento { get => fechaNacimiento; }

        [MaxLength(50)]
        public string Sexo { get => sexo; }
        [MaxLength(50)]
        public string Estado_civil { get => estado_civil; }
        public bool Es_becado { get => es_becado; }
        [MaxLength(200)]
        public string Direccion { get => direccion; }
        [MaxLength(100)]
        public string Carrera { get => carrera; }
        public decimal Costo_pension { get => costo_pension; }
        public int Semestre { get => semestre; }
    }
}