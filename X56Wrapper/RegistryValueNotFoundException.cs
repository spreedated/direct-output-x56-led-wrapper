using System;

namespace X56Wrapper
{
    public class RegistryValueNotFoundException : Exception
    {
        public RegistryValueNotFoundException() : base(@"DirectOutput value in key HKEY_LOCAL_MACHINE\SOFTWARE\Saitek\DirectOutput not found.")
        {
        }
    }
}
