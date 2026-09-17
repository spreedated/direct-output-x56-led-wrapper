using System;

namespace neXn.X56.DirectOutput
{
    public class RegistryKeyNotFoundException : Exception
    {
        public RegistryKeyNotFoundException() : base(@"HKEY_LOCAL_MACHINE\SOFTWARE\Saitek\DirectOutput key not found.")
        {
        }
    }
}
