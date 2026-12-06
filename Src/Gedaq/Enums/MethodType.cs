using System;

namespace Gedaq.Enums
{
    [Flags]
    internal enum MethodType
    {
        Sync = 1 << 0,

        Async = 1 << 1
    }
}