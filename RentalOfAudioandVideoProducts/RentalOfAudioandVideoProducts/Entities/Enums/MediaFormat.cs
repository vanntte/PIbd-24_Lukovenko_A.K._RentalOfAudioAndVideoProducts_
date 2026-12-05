using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentalOfAudioandVideoProducts.Entities.Enums
{
    [Flags]
    public enum MediaFormat
    {
        None = 0,

        CD = 1,

        DVD = 2
    }
}
