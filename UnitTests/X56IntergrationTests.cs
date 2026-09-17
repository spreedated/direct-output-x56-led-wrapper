using neXn.X56.DirectOutput;
using System.Threading.Tasks;

namespace UnitTests
{
    public class X56IntergrationTests
    {
        [Test]
        [Category("Hardware")]
        [Explicit("Requires a connected Logitech X56")]
        public async Task SetLed_RealX56_ChangesLighting()
        {
            bool result = false;

            using (X56Device device = new())
            {
                Assert.That(device.Open(), Is.True);
                result = await device.SetLed(DeviceSelection.Both, 255, 0, 0);
            }

            Assert.That(result, Is.True);
        }
    }
}
