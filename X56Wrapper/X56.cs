#pragma warning disable CA1873

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace neXn.X56.DirectOutput
{
    public partial class X56Device : IDisposable
    {
        private readonly ILogger _logger;
        private bool _isOpen;
        private readonly List<(Guid, IntPtr)> _deviceHandles = [];
        private bool _enumerationReady;
        private DirectOutput.EnumarateCallback cbFuncEnumarateDevice;
        private DirectOutput.DeviceCallback cbFuncNewDevice;
        private static readonly Guid ThrottleGuid = new("EE9E44A9-46CD-470B-B650-9C5859992240");
        private static readonly Guid StickGuid = new("40D17E5E-8091-409F-A2B5-24EF1915A812");

        internal IDirectOutput _directOutput;

        public (Guid, IntPtr)[] DeviceHandles => [.. _deviceHandles];

        private void EnumCallback(IntPtr device, IntPtr target)
        {
            // GUIDs
            // {EE9E44A9-46CD-470B-B650-9C5859992240} == THROTTLE
            // {40D17E5E-8091-409F-A2B5-24EF1915A812} == STICK
            _deviceHandles.Add((_directOutput.GetDeviceType(device), device));

            this.LogCallbackMessage(_directOutput.GetDeviceType(device));

            _enumerationReady = true;
        }

        private void DeviceCallback(IntPtr device, bool added, IntPtr target)
        {
            if (added)
            {
                if (_deviceHandles.Any(x => x.Item2 == device))
                {
                    return;
                }

                Guid deviceType = _directOutput.GetDeviceType(device);

                _deviceHandles.Add((deviceType, device));

                this.LogCallbackMessage(deviceType);

                return;
            }

            int index = _deviceHandles.FindIndex(x => x.Item2 == device);

            if (index < 0)
            {
                return;
            }

            Guid removedDeviceType = _deviceHandles[index].Item1;

            _deviceHandles.RemoveAt(index);

            this.LogCallbackMessage(removedDeviceType);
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
                (Guid, nint) throttle = _deviceHandles.FirstOrDefault(x => x.Item1 == ThrottleGuid);
                (Guid, nint) stick = _deviceHandles.FirstOrDefault(x => x.Item1 == StickGuid);

                switch (device)
                {
                    case DeviceSelection.Stick:
                        {
                            this.SetLedObject(stick.Item2, color, brightness);
                            break;
                        }
                    case DeviceSelection.Throttle:
                        {
                            this.SetLedObject(throttle.Item2, color, brightness);
                            break;
                        }
                    case DeviceSelection.Both:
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
            _directOutput.AddPage(deviceHandle, 1, 1);
            _directOutput.SetLed(deviceHandle, 1, 0, brightness);
            _directOutput.SetLed(deviceHandle, 1, 1, color);
            _directOutput.RemovePage(deviceHandle, 1);
        }

        #region Ctor
        public X56Device(ILogger logger = null)
        {
            _logger = logger ?? NullLogger.Instance;
            _directOutput = new DirectOutput(logger: logger);
        }
        #endregion

        public bool Open()
        {
            if (_isOpen)
            {
                return true;
            }

            try
            {
                // Enumaration of DirectInput devices
                _directOutput.Initialize();
                this.cbFuncEnumarateDevice = this.EnumCallback;
                _directOutput.Enumerate(this.cbFuncEnumarateDevice);
                this.cbFuncNewDevice = this.DeviceCallback;
                _directOutput.RegisterDeviceCallback(this.cbFuncNewDevice);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing DirectOutput");
                return false;
            }

            _isOpen = true;
            return true;
        }

        public bool Close()
        {
            if (!_isOpen)
            {
                return true;
            }

            try
            {
                _directOutput.Deinitialize();

                _isOpen = false;
                _deviceHandles.Clear();
                _enumerationReady = false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing DirectOutput");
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

        #region Logging
        [LoggerMessage(Level = LogLevel.Trace, Message = "Callback from device: {DeviceType}")]
        private partial void LogCallbackMessage(Guid deviceType);
        #endregion

        #region Dispose
        private bool disposedValue;
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    this.Close();
                }

                disposedValue = true;
            }
        }

        public void Dispose()
        {
            this.Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}