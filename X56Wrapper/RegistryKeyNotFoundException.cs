using System;

namespace X56Wrapper
{
    public class RegistryKeyNotFoundException : Exception
    {
        public RegistryKeyNotFoundException() : base(@"HKEY_LOCAL_MACHINE\SOFTWARE\Saitek\DirectOutput key not found.")
        {
        }
    }
}
