using PatronPrototipo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Protoype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExamenPrototype protoPatrones = new PatronesPrototype();
            ExamenPrototype protoProgramacion = new ProgramacionPrototype();
            ExamenPrototype protoBaseDatos = new BaseDatosPrototype();
            ExamenPrototype protoIngenieriaSoftware = new IngenieriaSoftwarePrototype();
            ExamenPrototype protoSistemasOperativos = new SistemasOperativosPrototype();
            ExamenPrototype protoIA = new InteligenciaArtificialPrototype();
            ExamenPrototype protoMate = new MatematicasPrototype();
            ExamenPrototype protoRedes = new RedesPrototype();


            ExamenPrototype examen1 = protoPatrones.Clone();
            examen1.Materia = "Patrones de Diseño";
            examen1.ClaveMateria = "SCD101";
            examen1.Docente = "Dr. Lopez";
            examen1.Grupo = "5A";
            examen1.Salon = "9105";

            Console.WriteLine(examen1.VerExamen());

            ExamenPrototype examen2 = protoRedes.Clone();
            examen2.Materia = "Redes y comunicaciones";
            examen2.ClaveMateria = "SCD101";
            examen2.Docente = "Dr. Lopez";
            examen2.Grupo = "5B";
            examen2.Salon = "9207";

            Console.WriteLine(examen2.VerExamen());

            ExamenPrototype examen3 = protoProgramacion.Clone();
            examen3.Materia = "Programación";
            examen3.ClaveMateria = "SCD102";
            examen3.Docente = "Ing. Ramirez";
            examen3.Grupo = "4A";
            examen3.Salon = "9205";

            Console.WriteLine(examen3.VerExamen());

            ExamenPrototype examen4 = protoBaseDatos.Clone();
            examen4.Materia = "Base de Datos";
            examen4.ClaveMateria = "SCD502";
            examen4.Docente = "Ing. Ramirez";
            examen4.Grupo = "4B";
            examen4.Salon = "9304";

            Console.WriteLine(examen4.VerExamen());


            ExamenPrototype examen5 = protoIngenieriaSoftware.Clone();
            examen5.Materia = "ingenieria de software";
            examen5.ClaveMateria = "SCD902";
            examen5.Docente = "Ing. Ramirez";
            examen5.Grupo = "4A";
            examen5.Salon = "LAB D";

            Console.WriteLine(examen5.VerExamen());

            ExamenPrototype examen6 = protoSistemasOperativos.Clone();
            examen6.Materia = "Sistemas operativos";
            examen6.ClaveMateria = "SCD902";
            examen6.Docente = "Ing. Brandito";
            examen6.Grupo = "3A";
            examen6.Salon = "LAB C";

            Console.WriteLine(examen6.VerExamen());

            ExamenPrototype examen7 = protoIA.Clone();
            examen7.Materia = "inteligencia artificial";
            examen7.ClaveMateria = "SCD902";
            examen7.Docente = "Ing. Brandito";
            examen7.Grupo = "5A";
            examen7.Salon = "LAB A";

            Console.WriteLine(examen7.VerExamen());

            ExamenPrototype examen8 = protoMate.Clone();
            examen8.Materia = "Matematicas";
            examen8.ClaveMateria = "SCD902";
            examen8.Docente = "Ing. Brandito";
            examen8.Grupo = "5A";
            examen8.Salon = "9201";

            Console.WriteLine(examen8.VerExamen());


            Console.ReadKey();
        }
    }
}
