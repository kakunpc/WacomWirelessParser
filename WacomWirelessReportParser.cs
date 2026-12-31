using System.Numerics;
using System.Runtime.CompilerServices;
using OpenTabletDriver.Plugin.Tablet;

namespace WacomWirelessParser
{
    // Parser for the 9-byte pen reports sent by the Wacom ACK-40401 wireless
    // receiver (VID 056A PID 0084), e.g. with CTH-680 / CTH-470.
    // Layout: [status][X u16 LE][Y u16 LE][pressure u16 LE][hover][0]
    // status: 0x80 = out of range, bit6 = pen in range, bit0 = tip,
    //         bit1/bit2 = pen buttons, bit3 = eraser, bit7 = near proximity.
    public class WacomWirelessReportParser : IReportParser<IDeviceReport>
    {
        public IDeviceReport Parse(byte[] report)
        {
            if (report.Length == 10 && report[0] == 0x02)
                report = report[1..];

            if (report.Length == 64)
                return new WacomWirelessAuxReport(report);

            if (report.Length != 9)
                return new DeviceReport(report);

            if (report[0] == 0x80)
                return new OutOfRangeReport(report);

            if ((report[0] & 0x40) != 0)
                return new WacomWirelessTabletReport(report);

            return new DeviceReport(report);
        }
    }

    public struct WacomWirelessTabletReport : ITabletReport, IEraserReport, IProximityReport
    {
        public WacomWirelessTabletReport(byte[] report)
        {
            Raw = report;
            Position = new Vector2
            {
                X = Unsafe.ReadUnaligned<ushort>(ref report[1]),
                Y = Unsafe.ReadUnaligned<ushort>(ref report[3])
            };
            Pressure = Unsafe.ReadUnaligned<ushort>(ref report[5]);
            PenButtons =
            [
                (report[0] & 0x02) != 0,
                (report[0] & 0x04) != 0,
            ];
            Eraser = (report[0] & 0x08) != 0;
            NearProximity = (report[0] & 0x80) != 0;
            HoverDistance = report[7];
        }

        public byte[] Raw { set; get; }
        public Vector2 Position { set; get; }
        public uint Pressure { set; get; }
        public bool[] PenButtons { set; get; }
        public bool Eraser { set; get; }
        public bool NearProximity { set; get; }
        public uint HoverDistance { set; get; }
    }
    public struct WacomWirelessAuxReport : IAuxReport
    {
        public WacomWirelessAuxReport(byte[] report)
        {
            Raw = report;
            // byte 3 bits 0-3: express keys (top-left, bottom-left, top-right, bottom-right)
            AuxButtons =
            [
                (report[3] & 0x01) != 0,
                (report[3] & 0x02) != 0,
                (report[3] & 0x04) != 0,
                (report[3] & 0x08) != 0,
            ];
        }

        public byte[] Raw { set; get; }
        public bool[] AuxButtons { set; get; }
    }
}
