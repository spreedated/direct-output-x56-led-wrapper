using Moq;
using neXn.X56.DirectOutput;
using NUnit.Framework.Internal;
using System;
using System.Threading.Tasks;

namespace UnitTests
{
    [TestFixture]
    public class X56DeviceTests
    {
        private static readonly Guid StickGuid = new("40D17E5E-8091-409F-A2B5-24EF1915A812");
        private static readonly Guid ThrottleGuid = new("EE9E44A9-46CD-470B-B650-9C5859992240");
        private static readonly nint StickHandle = 100;
        private static readonly nint ThrottleHandle = 200;

        private Mock<IDirectOutput> _directOutput;
        private X56Device _device;

        [SetUp]
        public void Setup()
        {
            _directOutput = new(MockBehavior.Strict);

            _device = new X56Device
            {
                _directOutput = _directOutput.Object
            };
        }

        private void SetupOpenedDevice(Action<DirectOutput.EnumarateCallback> enumerationCallback)
        {
            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>())).Callback<DirectOutput.EnumarateCallback>(callback => enumerationCallback(callback));
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>()));
            _directOutput.Setup(x => x.Deinitialize());
        }

        private void SetupDevice(nint handle, Guid guid)
        {
            _directOutput.Setup(x => x.GetDeviceType(handle)).Returns(guid);
        }

        private void SetupLedCalls(nint handle)
        {
            _directOutput.Setup(x => x.AddPage(handle, 1, 1));
            _directOutput.Setup(x => x.SetLed(handle, 1, It.IsAny<int>(), It.IsAny<int>()));
            _directOutput.Setup(x => x.RemovePage(handle, 1));
        }

        [Test]
        public void Open_InitializesAndRegistersCallbacks()
        {
            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()));
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>()));
            _directOutput.Setup(x => x.Deinitialize());

            bool result = _device.Open();

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.Initialize(), Times.Once);
            _directOutput.Verify(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()),Times.Once);
            _directOutput.Verify(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>()),Times.Once);
        }

        [Test]
        public void Open_EnumerationCallback_AddsDevice()
        {
            DirectOutput.EnumarateCallback enumerationCallback = null;

            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>())).Callback<DirectOutput.EnumarateCallback>(callback => enumerationCallback = callback);
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>()));
            _directOutput.Setup(x => x.GetDeviceType(StickHandle)).Returns(StickGuid);
            _directOutput.Setup(x => x.Deinitialize());

            Assert.That(_device.Open(), Is.True);

            _directOutput.Verify(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()), Times.Once);

            Assert.That(enumerationCallback, Is.Not.Null);

            enumerationCallback(StickHandle,nint.Zero);

            Assert.That(_device.DeviceHandles, Has.Length.EqualTo(1));

            using (Assert.EnterMultipleScope())
            {
                Assert.That(_device.DeviceHandles[0].Item1,Is.EqualTo(StickGuid));
                Assert.That(_device.DeviceHandles[0].Item2,Is.EqualTo(StickHandle));
            }
        }

        [Test]
        public void DeviceCallback_DeviceAdded_AddsHandle()
        {
            DirectOutput.DeviceCallback deviceCallback = null;

            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()));
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>())).Callback<DirectOutput.DeviceCallback>(callback => deviceCallback = callback);
            _directOutput.Setup(x => x.GetDeviceType(ThrottleHandle)).Returns(ThrottleGuid);
            _directOutput.Setup(x => x.Deinitialize());

            Assert.That(_device.Open(), Is.True);

            deviceCallback(ThrottleHandle, true, nint.Zero);

            Assert.That(_device.DeviceHandles,Has.Length.EqualTo(1));
            Assert.That(_device.DeviceHandles[0],Is.EqualTo((ThrottleGuid, ThrottleHandle)));
        }

        [Test]
        public void DeviceCallback_DeviceRemoved_RemovesHandle()
        {
            DirectOutput.EnumarateCallback enumerationCallback = null;
            DirectOutput.DeviceCallback deviceCallback = null;

            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>())).Callback<DirectOutput.EnumarateCallback>(callback => enumerationCallback = callback);
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>())).Callback<DirectOutput.DeviceCallback>(callback => deviceCallback = callback);
            _directOutput.Setup(x => x.GetDeviceType(StickHandle)).Returns(StickGuid);
            _directOutput.Setup(x => x.Deinitialize());

            Assert.That(_device.Open(), Is.True);

            enumerationCallback(StickHandle, nint.Zero);

            Assert.That(_device.DeviceHandles,Has.Length.EqualTo(1));

            deviceCallback(StickHandle,false,nint.Zero);

            Assert.That(_device.DeviceHandles,Is.Empty);
        }

        [Test]
        public void DeviceCallback_DeviceAlreadyKnown_DoesNotAddDuplicate()
        {
            DirectOutput.DeviceCallback deviceCallback = null;

            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()));
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>())).Callback<DirectOutput.DeviceCallback>(callback => deviceCallback = callback);
            _directOutput.Setup(x => x.GetDeviceType(StickHandle)).Returns(StickGuid);
            _directOutput.Setup(x => x.Deinitialize());

            Assert.That(_device.Open(), Is.True);

            deviceCallback(StickHandle, true, nint.Zero);

            Assert.That(_device.DeviceHandles, Has.Length.EqualTo(1));
        }

        [Test]
        public async Task SetLed_EnumerationNotReady_ReturnsFalse()
        {
            _directOutput.Setup(x => x.Deinitialize());

            bool result = await _device.SetLed(DeviceSelection.Stick, 255, 0, 0);

            Assert.That(result, Is.False);

            _directOutput.Verify(x => x.SetLed(It.IsAny<nint>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()),Times.Never);
        }

        [Test]
        public async Task SetLed_Stick_WritesOnlyToStick()
        {
            DirectOutput.EnumarateCallback enumerationCallback = null;

            this.SetupOpenedDevice(callback => enumerationCallback = callback);
            this.SetupDevice(StickHandle, StickGuid);
            this.SetupDevice(ThrottleHandle, ThrottleGuid);

            this.SetupLedCalls(StickHandle);

            Assert.That(_device.Open(), Is.True);

            enumerationCallback(StickHandle, nint.Zero);
            enumerationCallback(ThrottleHandle, nint.Zero);

            bool result = await _device.SetLed(DeviceSelection.Stick, 0x123456, 75);

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.AddPage(StickHandle,1 ,1), Times.Once);
            _directOutput.Verify(x => x.SetLed(StickHandle, 1, 0, 75), Times.Once);
            _directOutput.Verify(x => x.SetLed(StickHandle, 1, 1, 0x123456), Times.Once);
            _directOutput.Verify(x => x.RemovePage(StickHandle, 1), Times.Once);
            _directOutput.Verify(x => x.SetLed(ThrottleHandle, It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Test]
        public async Task SetLed_Both_WritesToStickAndThrottle()
        {
            DirectOutput.EnumarateCallback enumerationCallback = null;

            this.SetupOpenedDevice(callback => enumerationCallback = callback);

            this.SetupDevice(StickHandle,StickGuid);
            this.SetupDevice(ThrottleHandle,ThrottleGuid);

            this.SetupLedCalls(StickHandle);
            this.SetupLedCalls(ThrottleHandle);

            Assert.That(_device.Open(), Is.True);

            enumerationCallback(StickHandle,nint.Zero);
            enumerationCallback(ThrottleHandle,nint.Zero);

            bool result = await _device.SetLed(DeviceSelection.Both,0xABCDEF,50);

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.SetLed(StickHandle, 1, 1,0xABCDEF),Times.Once);
            _directOutput.Verify(x => x.SetLed(ThrottleHandle, 1, 1, 0xABCDEF),Times.Once);
        }

        [Test]
        public async Task SetLed_RgbValues_SendsConvertedColor()
        {
            DirectOutput.EnumarateCallback enumerationCallback = null;

            this.SetupOpenedDevice(callback => enumerationCallback = callback);
            this.SetupDevice(StickHandle, StickGuid);

            this.SetupLedCalls(StickHandle);

            Assert.That(_device.Open(), Is.True);

            enumerationCallback(StickHandle, nint.Zero);

            int expectedColor = ColorCoding.RgbToInt32(255, 128,64);

            bool result = await _device.SetLed(DeviceSelection.Stick,255, 128, 64);

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.SetLed(StickHandle, 1, 1, expectedColor), Times.Once);
        }

        [Test]
        public void Open_DirectOutputThrows_ReturnsFalse()
        {
            _directOutput.Setup(x => x.Initialize()).Throws<InvalidOperationException>();
            _directOutput.Setup(x => x.Deinitialize());

            bool result = _device.Open();

            Assert.That(result, Is.False);
        }

        [Test]
        public void Close_WhenOpened_DeinitializesDirectOutput()
        {
            _directOutput.Setup(x => x.Initialize());
            _directOutput.Setup(x => x.Enumerate(It.IsAny<DirectOutput.EnumarateCallback>()));
            _directOutput.Setup(x => x.RegisterDeviceCallback(It.IsAny<DirectOutput.DeviceCallback>()));
            _directOutput.Setup(x => x.Deinitialize());

            Assert.That(_device.Open(), Is.True);

            bool result = _device.Close();

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.Deinitialize(), Times.Once);
        }

        [Test]
        public void Close_WhenNotOpened_DoesNotDeinitialize()
        {
            bool result = _device.Close();

            Assert.That(result, Is.True);

            _directOutput.Verify(x => x.Deinitialize(), Times.Never);
        }

        [TearDown]
        public void TearDown()
        {
            _device?.Dispose();
        }
    }
}
