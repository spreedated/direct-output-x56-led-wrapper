using System;
using System.Collections.Generic;

namespace neXn.X56.DirectOutput
{
    public static class ColorCoding
    {
        public static int RgbToInt32(ushort red, ushort green, ushort blue)
        {
            return (int)Math.Round(Math.Pow(256d, 2d) * red + 256 * green + blue);
        }

        public static List<short> Int32ToRgb(int @base)
        {
            List<short> Int32_to_RGBRet = [];

            short Red = (short)Math.Round(@base / Math.Pow(256d, 2d));
            short Green = (short)Math.Round(@base / 256d % 256d);
            short Blue = (short)(@base % 256);
            Int32_to_RGBRet.Add(Red);
            Int32_to_RGBRet.Add(Green);
            Int32_to_RGBRet.Add(Blue);

            return Int32_to_RGBRet;
        }
    }
}
