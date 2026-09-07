using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace X56Wrapper
{
    public class X56
    {
        private readonly ILogger _logger;
        private readonly List<(Guid, IntPtr)> _deviceHandles = [];
        private bool _enumerationReady;
        private readonly DirectOutput dcObj;
        private DirectOutput.EnumarateCallback cbFuncEnumarateDevice;
        private DirectOutput.DeviceCallback cbFuncNewDevice;

        public (Guid, IntPtr)[] DeviceHandles => [.. this._deviceHandles];

        #region Ctor
        public X56(ILogger logger = null)
        {
            _logger = logger;
            dcObj = new(logger: logger);
        }
        #endregion

        private void EnumCallback(IntPtr device, IntPtr target)
        {
            // GUIDs
            // {EE9E44A9-46CD-470B-B650-9C5859992240} == THROTTLE
            // {40D17E5E-8091-409F-A2B5-24EF1915A812} == STICK
            this._deviceHandles.Add((this.dcObj.GetDeviceType(device), device));

            _logger?.LogTrace("Callback from device: {DeviceType}", this.dcObj.GetDeviceType(device).ToString());

            _enumerationReady = true;
        }

        private void DeviceCallback(IntPtr device, bool added, IntPtr target)
        {
            _logger?.LogTrace("Callback from device: {DeviceType}", this.dcObj.GetDeviceType(device).ToString());

            bool fnd = false;
            foreach (var dcv in this._deviceHandles)
            {
                if (dcv.Item1 == this.dcObj.GetDeviceType(device))
                {
                    // need to be improved to actually update the DeviceHandles List (adding & removing items)
                    fnd = true;
                }
            }
            if (!fnd)
            {
                this._deviceHandles.Add((this.dcObj.GetDeviceType(device), device));
            }
        }

        private async Task<bool> SendToDevice(DeviceSelection device, int color, short brightness)
        {
            if (!this._enumerationReady)
            {
                _logger.LogWarning("Device enumeration not ready. Cannot send LED settings.");
                return false;
            }

            await Task.Run(() =>
            {
                (Guid, nint) throttle = this._deviceHandles.FirstOrDefault(x => x.Item1.ToString().StartsWith("EE9E44A9", StringComparison.CurrentCultureIgnoreCase));
                (Guid, nint) stick = this._deviceHandles.FirstOrDefault(x => x.Item1.ToString().StartsWith("40D17E5E", StringComparison.CurrentCultureIgnoreCase));

                switch (device)
                {
                    case 0: // Stick
                        {
                            this.SetLedObject(stick.Item2, color, brightness);
                            break;
                        }
                    case (DeviceSelection)1: // Throttle
                        {
                            this.SetLedObject(throttle.Item2, color, brightness);
                            break;
                        }
                    case (DeviceSelection)2: // Both
                        {
                            this.SetLedObject(throttle.Item2, color, brightness);
                            this.SetLedObject(stick.Item2, color, brightness);
                            break;
                        }
                }
            });

            return true;
        }

        private void SetLedObject(nint deviceHandle, int color, short brightness)
        {
            this.dcObj.AddPage(deviceHandle, 1, 1);
            this.dcObj.SetLed(deviceHandle, 1, 0, brightness);
            this.dcObj.SetLed(deviceHandle, 1, 1, color);
            this.dcObj.RemovePage(deviceHandle, 1);
        }

        public bool Open()
        {
            try
            {
                // Enumaration of DirectInput devices
                this.dcObj.Initialize();
                this.cbFuncEnumarateDevice = this.EnumCallback;
                this.dcObj.Enumerate(this.cbFuncEnumarateDevice);
                this.cbFuncNewDevice = this.DeviceCallback;
                this.dcObj.RegisterDeviceCallback(this.cbFuncNewDevice);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error initializing DirectOutput");
                return false;
            }
            return true;
        }

        public bool Close()
        {
            try
            {
                this.dcObj.Deinitialize();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error closing DirectOutput");
                return false;
            }
            return true;
        }

        public async Task<bool> SetLed(DeviceSelection device, short red, short green, short blue, short brightness = 100)
        {
            return await this.SendToDevice(device, ColorCoding.RgbToInt32((ushort)red, (ushort)green, (ushort)blue), brightness);
        }

        public async Task<bool> SetLed(DeviceSelection device, int color, short brightness = 100)
        {
            return await this.SendToDevice(device, color, brightness);
        }
    }
}