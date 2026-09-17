using System;
using System.Collections.Generic;

namespace neXn.X56.DirectOutput
{
    public class HResultException : Exception
    {
        public const int S_OK = 0x0;
        public const int E_OUTOFMEMORY = -2147024882;
        public const int E_NOTIMPL = -2147467263;
        public const int E_INVALIDARG = -2147024809;
        public const int E_PAGENOTACTIVE = -16515071;
        public const int E_HANDLE = -2147024890;
        public const int E_UNKNOWN_1 = 1371045091;

        public HResultException(int result, Dictionary<int, string> errorsMap) : base(errorsMap[result])
        {
            this.HResult = result;
        }
    }
}
