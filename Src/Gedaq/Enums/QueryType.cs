using System;

namespace Gedaq.Enums
{
    [Flags]
    internal enum QueryType
    {
        Read = 1 << 0,

        NonQuery = 1 << 1,

        Scalar = 1 << 2
    }
}