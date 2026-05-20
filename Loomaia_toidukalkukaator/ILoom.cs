using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_toidukalkukaator
{
    interface ILoom
    {
        double ArvutaToiduvajadus();

        void KuvaInfo();

        string ToiduTuup { get; }
    }
}
