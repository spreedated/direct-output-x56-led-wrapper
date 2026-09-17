using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace neXn.X56.DirectOutput
{
    public class DirectOutput : IDirectOutput
    {
        public const int IsActive = 0x1;
        private readonly ILogger _logger;
        private const string INVALID_DEVICE_HANDLE = "Invalid device handle.";
        private const string INVALID_ARGUMENT = "Invalid argument.";

        // Callbacks
        public delegate void EnumarateCallback(IntPtr device, IntPtr target);
        public delegate void DeviceCallback(IntPtr device, bool added, IntPtr target);
        public delegate void SoftButtonCallback(IntPtr device, uint buttons, IntPtr target);
        public delegate void PageCallback(IntPtr device, uint page, bool activated, IntPtr target);

        // Library functions
        private delegate int DirectOutput_Initialize([MarshalAs(UnmanagedType.LPWStr)] string appName);
        private delegate int DirectOutput_Deinitialize();
        private delegate int DirectOutput_RegisterDeviceCallback([MarshalAs(UnmanagedType.FunctionPtr)] DeviceCallback callback, IntPtr target);


        private delegate int DirectOutput_Enumerate([MarshalAs(UnmanagedType.FunctionPtr)] EnumarateCallback callback, IntPtr target);
        private delegate int DirectOutput_GetDeviceType(IntPtr device, out Guid guidType);
        private delegate int DirectOutput_GetDeviceInstance(IntPtr device, out Guid guidInstance);

        private delegate int DirectOutput_AddPage(IntPtr device, int page, int flags);
        private delegate int DirectOutput_RemovePage(IntPtr device, int page);
        private delegate int DirectOutput_SetLed(IntPtr device, int page, int index, int value);

        // Functions placeholders
        private DirectOutput_Initialize _initialize;
        private DirectOutput_Deinitialize _deinitialize;
        private DirectOutput_RegisterDeviceCallback _registerDeviceCallback;

        private DirectOutput_Enumerate _enumerate;
        private DirectOutput_GetDeviceType _getDeviceType;
        private DirectOutput_GetDeviceInstance _getDeviceInstance;

        private DirectOutput_AddPage _addPage;
        private DirectOutput_RemovePage _removePage;
        private DirectOutput_SetLed _setLed;

        private const string directOutputKey = @"SOFTWARE\Saitek\DirectOutput";
        private readonly IntPtr hModule;

        #region Ctor
        public DirectOutput(string libPath = null, ILogger logger = null)
        {
            _logger = logger;

            if (libPath is null)
            {
                var key = Registry.LocalMachine.OpenSubKey(directOutputKey);
                if (key is null)
                {
                    _logger?.LogError("DirectOutput registry key not found.");
                    return;
                }

                string value = Conversions.ToString(key.GetValue("DirectOutput"));
                if (value is null)
                {
                    _logger?.LogError("Invalid DirectOutput library path.");
                    return;
                }

                libPath = value.ToString();
            }

            this.hModule = DllHelper.LoadLibrary(libPath);

            this.InitializeLibraryFunctions();
        }
        #endregion

        private void InitializeLibraryFunctions()
        {
            this._initialize = DllHelper.GetFunction<DirectOutput_Initialize>(this.hModule, "DirectOutput_Initialize");
            this._deinitialize = DllHelper.GetFunction<DirectOutput_Deinitialize>(this.hModule, "DirectOutput_Deinitialize");
            this._registerDeviceCallback = DllHelper.GetFunction<DirectOutput_RegisterDeviceCallback>(this.hModule, "DirectOutput_RegisterDeviceCallback");

            this._enumerate = DllHelper.GetFunction<DirectOutput_Enumerate>(this.hModule, "DirectOutput_Enumerate");
            this._getDeviceType = DllHelper.GetFunction<DirectOutput_GetDeviceType>(this.hModule, "DirectOutput_GetDeviceType");
            this._getDeviceInstance = DllHelper.GetFunction<DirectOutput_GetDeviceInstance>(this.hModule, "DirectOutput_GetDeviceInstance");

            this._addPage = DllHelper.GetFunction<DirectOutput_AddPage>(this.hModule, "DirectOutput_AddPage");
            this._removePage = DllHelper.GetFunction<DirectOutput_RemovePage>(this.hModule, "DirectOutput_RemovePage");
            this._setLed = DllHelper.GetFunction<DirectOutput_SetLed>(this.hModule, "DirectOutput_SetLed");
        }

        /// <summary>
        /// Initialize the DirectOutput library.
        /// </summary>
        /// <param name="appName">String that specifies the name of the application. Optional</param>
        /// <remarks>
        /// This function must be called before calling any others. Call this function when you want to initialize the DirectOutput library.
        /// </remarks>
        /// <exception cref="HResultException"></exception>
        public void Initialize(string appName = "DirectOutputCSharpWrapper")
        {
            if (_initialize == null)
            {
                _logger?.LogWarning("DirectOutput library functions are not initialized. Ensure the library is loaded correctly.");
                return;
            }

            int retVal = _initialize(appName);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_OUTOFMEMORY, "There was insufficient memory to complete this call." },
                    { HResultException.E_INVALIDARG, INVALID_ARGUMENT },
                    { HResultException.E_HANDLE, "The DirectOutputManager prcess could not be found." }
                };

                _logger?.LogError("DirectOutput initialization failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public void Deinitialize()
        {
            if (_deinitialize == null)
            {
                _logger?.LogWarning("DirectOutput library functions are not initialized. Ensure the library is loaded correctly.");
                return;
            }

            int retVal = _deinitialize();

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_HANDLE, "DirectOutput was not initialized or was already deinitialized." }
                };

                _logger?.LogError("DirectOutput deinitialization failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public void RegisterDeviceCallback(DeviceCallback callback)
        {
            if (_registerDeviceCallback == null)
            {
                _logger?.LogWarning("DirectOutput library functions are not initialized. Ensure the library is loaded correctly.");
                return;
            }

            int retVal = _registerDeviceCallback(callback, new IntPtr());

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_HANDLE, "DirectOutput was not initialized." }
                };

                _logger?.LogError("RegisterDeviceCallback failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public void Enumerate(EnumarateCallback callback)
        {
            if (_enumerate == null)
            {
                _logger?.LogWarning("DirectOutput library functions are not initialized. Ensure the library is loaded correctly.");
                return;
            }

            int retVal = _enumerate(callback, new IntPtr());

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_HANDLE, "DirectOutput was not initialized." }
                };

                _logger?.LogError("Enumerate failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public Guid GetDeviceType(IntPtr device)
        {
            Guid guidType;
            int retVal = this._getDeviceType(device, out guidType);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_INVALIDARG, INVALID_ARGUMENT },
                    { HResultException.E_HANDLE, INVALID_DEVICE_HANDLE }
                };

                _logger?.LogError("GetDeviceType failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }

            return guidType;
        }

        public Guid GetDeviceInstance(IntPtr device)
        {
            Guid guidType;
            int retVal = this._getDeviceInstance(device, out guidType);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_NOTIMPL, "This device does not support DirectInput." },
                    { HResultException.E_INVALIDARG, INVALID_ARGUMENT },
                    { HResultException.E_HANDLE, INVALID_DEVICE_HANDLE }
                };

                _logger?.LogError("GetDeviceInstance failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }

            return guidType;
        }

        public void AddPage(IntPtr device, int page, int active)
        {
            int retVal = this._addPage(device, page, active);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_OUTOFMEMORY, "Insufficient memory to complete the request." },
                    { HResultException.E_INVALIDARG, "The page parameter already exists." },
                    { HResultException.E_HANDLE, INVALID_DEVICE_HANDLE }
                };

                _logger?.LogError("AddPage failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public void RemovePage(IntPtr device, int page)
        {
            int retVal = this._removePage(device, page);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_INVALIDARG, "The page parameter argument does not reference a valid page id." },
                    { HResultException.E_HANDLE, INVALID_DEVICE_HANDLE }
                };

                _logger?.LogError("RemovePage failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }

        public void SetLed(IntPtr device, int page, int led, int value)
        {
            int retVal = this._setLed(device, page, led, value);

            if (retVal != HResultException.S_OK)
            {
                var errorsMap = new Dictionary<int, string>()
                {
                    { HResultException.E_PAGENOTACTIVE, "The specified page is not active. Displaying information is not permitted when the page is not active." },
                    { HResultException.E_INVALIDARG, "The dwPage argument does not reference a valid page id, or the dwIndex argument does not specifiy a valid LED id." },
                    { HResultException.E_HANDLE, INVALID_DEVICE_HANDLE }
                };

                _logger?.LogError("SetLed failed with error code: {ErrorCode}", retVal);

                throw new HResultException(retVal, errorsMap);
            }
        }
    }
}