using System;

namespace neXn.X56.DirectOutput
{
    public interface IDirectOutput
    {
        public void Initialize(string appName = "DirectOutputCSharpWrapper");
        public void Deinitialize();

        public void Enumerate(DirectOutput.EnumarateCallback callback);

        public void RegisterDeviceCallback(DirectOutput.DeviceCallback callback);

        public Guid GetDeviceType(nint device);

        public void AddPage(nint device, int page, int active);

        public void SetLed(nint device, int page, int led, int value);

        public void RemovePage(nint device, int page);
    }
}
