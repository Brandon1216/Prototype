using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronPrototipo
{
    public abstract class ExamenPrototype
    {
        protected string _claveMateria;
        protected string _materia;
        protected string _docente;
        protected string _salon;
        protected string _grupo;

        public string ClaveMateria { set => _claveMateria = value; }
        public string Materia { set => _materia = value; }
        public string Docente { set => _docente = value; }
        public string Salon { set => _salon = value; }
        public string Grupo { set => _grupo = value; }

        public abstract ExamenPrototype Clone();

        public abstract string VerExamen();
    }
}