using PatronPrototipo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Protoype
{
    public class SistemasOperativosPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (SistemasOperativosPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Materia {_materia} Clave {_claveMateria} Docente {_docente} Grupo {_grupo} Salon {_salon}";
        }
    }
}
