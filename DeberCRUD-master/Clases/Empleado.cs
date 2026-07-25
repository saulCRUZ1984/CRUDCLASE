using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeberCRUD.Clases
{
    // ============================================================
    //  Empleado.cs — Clase principal del CRUD
    //  Campos: 15 propiedades que cubren datos personales,
    //          laborales y de contrato del empleado.
    //  Controles usados:
    //    TextBox       → cedula, nombres, apellidos, direccion,
    //                    telefono, correo, cargo, sueldo
    //    DateTimePicker→ fechaNacimiento, fechaIngreso
    //    RadioButton   → sexo
    //    ComboBox      → estadoCivil, departamento, tipoContrato
    //    CheckBox      → tieneHijos
    //    NumericUpDown → numerohijos (solo si tieneHijos)
    // ============================================================
    public class Empleado
    {
        // ── Atributos (campos privados) ──────────────────────
        private string cedula;              // TextBox
        private string nombres;             // TextBox
        private string apellidos;           // TextBox
        private DateTime fechaNacimiento;   // DateTimePicker
        private string sexo;                // RadioButton (Masculino / Femenino)
        private string estadoCivil;         // ComboBox
        private string direccion;           // TextBox
        private string telefono;            // TextBox
        private string correo;              // TextBox
        private string departamento;        // ComboBox
        private string cargo;               // TextBox
        private decimal sueldo;             // TextBox
        private string tipoContrato;        // ComboBox
        private DateTime fechaIngreso;      // DateTimePicker
        private bool tieneHijos;            // CheckBox
        private int numeroHijos;            // NumericUpDown

        // ── Constructor completo ──────────────────────────────
        public Empleado(string cedula, string nombres, string apellidos,
            DateTime fechaNacimiento, string sexo, string estadoCivil,
            string direccion, string telefono, string correo,
            string departamento, string cargo, decimal sueldo,
            string tipoContrato, DateTime fechaIngreso,
            bool tieneHijos, int numeroHijos)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.estadoCivil = estadoCivil;
            this.direccion = direccion;
            this.telefono = telefono;
            this.correo = correo;
            this.departamento = departamento;
            this.cargo = cargo;
            this.sueldo = sueldo;
            this.tipoContrato = tipoContrato;
            this.fechaIngreso = fechaIngreso;
            this.tieneHijos = tieneHijos;
            this.numeroHijos = numeroHijos;
        }

        // ── Método actualizar (modo edición) ──────────────────
        public void actualizar(string nombres, string apellidos,
            DateTime fechaNacimiento, string sexo, string estadoCivil,
            string direccion, string telefono, string correo,
            string departamento, string cargo, decimal sueldo,
            string tipoContrato, DateTime fechaIngreso,
            bool tieneHijos, int numeroHijos)
        {
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.fechaNacimiento = fechaNacimiento;
            this.sexo = sexo;
            this.estadoCivil = estadoCivil;
            this.direccion = direccion;
            this.telefono = telefono;
            this.correo = correo;
            this.departamento = departamento;
            this.cargo = cargo;
            this.sueldo = sueldo;
            this.tipoContrato = tipoContrato;
            this.fechaIngreso = fechaIngreso;
            this.tieneHijos = tieneHijos;
            this.numeroHijos = numeroHijos;
        }

        // ── Propiedades (solo lectura) ────────────────────────
        public string Cedula          { get => cedula; }
        public string Nombres         { get => nombres; }
        public string Apellidos       { get => apellidos; }
        public DateTime FechaNacimiento { get => fechaNacimiento; }
        public string Sexo            { get => sexo; }
        public string EstadoCivil     { get => estadoCivil; }
        public string Direccion       { get => direccion; }
        public string Telefono        { get => telefono; }
        public string Correo          { get => correo; }
        public string Departamento    { get => departamento; }
        public string Cargo           { get => cargo; }
        public decimal Sueldo         { get => sueldo; }
        public string TipoContrato    { get => tipoContrato; }
        public DateTime FechaIngreso  { get => fechaIngreso; }
        public bool TieneHijos        { get => tieneHijos; }
        public int NumeroHijos        { get => numeroHijos; }
    }
}
