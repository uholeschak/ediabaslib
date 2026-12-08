using System;
using System.Collections;

namespace BMW.Rheingold.CoreFramework.UnitConverter
{
    [AuthorAPI]
    public static class UnitConverter
    {
        private static readonly Hashtable ConversionFactors;

        static UnitConverter()
        {
            ConversionFactors = new Hashtable();
            InitConversionValuesHashtable();
        }

        public static double ConvertUnit(Enum fromUnit, Enum toUnit, double value)
        {
            double result = 0.0;
            if (fromUnit.ToString().Equals(FuelConsumptionUnit.MilesPerGallon.ToString()) || toUnit.ToString().Equals(FuelConsumptionUnit.MilesPerGallon.ToString()))
            {
                if (fromUnit.ToString().Equals(FuelConsumptionUnit.MilesPerGallon.ToString()) && toUnit.ToString().Equals(FuelConsumptionUnit.MilesPerGallon.ToString()))
                {
                    return value;
                }
                return 235.2145833 / value;
            }
            if (fromUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()) || toUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()))
            {
                if (fromUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()) && toUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()))
                {
                    result = value;
                }
                else
                {
                    if (fromUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()))
                    {
                        result = 5.0 / 9.0 * (value - 32.0);
                    }
                    if (toUnit.ToString().Equals(TemperatureUnit.Fahrenheit.ToString()))
                    {
                        result = 1.8 * value + 32.0;
                    }
                }
                return result;
            }
            if (Enum.GetUnderlyingType(fromUnit.GetType()) == Enum.GetUnderlyingType(toUnit.GetType()))
            {
                return value * (double)ConversionFactors[toUnit] / (double)ConversionFactors[fromUnit];
            }
            throw new ArgumentException("The Units you want to convert must be of the same type!");
        }

        private static void InitConversionValuesHashtable()
        {
            ConversionFactors.Add(AreaUnit.SquareMeter, 1.0);
            ConversionFactors.Add(AreaUnit.SquareKilometer, 1E-06);
            ConversionFactors.Add(AreaUnit.SquareDecimeter, 100.0);
            ConversionFactors.Add(AreaUnit.SquareCentimeter, 10000.0);
            ConversionFactors.Add(AreaUnit.SquareMile, 3.861021585424458E-07);
            ConversionFactors.Add(AreaUnit.SquareFoot, 10.76391041670972);
            ConversionFactors.Add(AreaUnit.SquareInch, 1550.0031000062);
            ConversionFactors.Add(DensityUnit.GramPerCubicMeter, 1000.0);
            ConversionFactors.Add(DensityUnit.KilogramPerCubicMeter, 1.0);
            ConversionFactors.Add(DensityUnit.PoundPerCubicInch, 3.612729814775342E-05);
            ConversionFactors.Add(DensityUnit.PoundPerGallon, 0.0083454063545262);
            ConversionFactors.Add(LengthUnit.Meter, 1.0);
            ConversionFactors.Add(LengthUnit.Kilometer, 0.001);
            ConversionFactors.Add(LengthUnit.Centimeter, 100.0);
            ConversionFactors.Add(LengthUnit.Mile, 0.000621371192237334);
            ConversionFactors.Add(LengthUnit.Yard, 1.093613298337708);
            ConversionFactors.Add(LengthUnit.Foot, 3.280839895013123);
            ConversionFactors.Add(LengthUnit.Inch, 39.37007874015748);
            ConversionFactors.Add(EnergyUnit.KiloWattHour, 0.001);
            ConversionFactors.Add(EnergyUnit.WattHour, 1.0);
            ConversionFactors.Add(OutputUnit.HorsePower, 0.0013596216173039);
            ConversionFactors.Add(OutputUnit.Kilowatt, 0.001);
            ConversionFactors.Add(OutputUnit.Watt, 1.0);
            ConversionFactors.Add(FuelConsumptionUnit.LiterPer100Kilometers, 1.0);
            ConversionFactors.Add(SpeedUnit.KilometerPerHour, 1.0);
            ConversionFactors.Add(SpeedUnit.MilesPerHour, 0.62137119223);
            ConversionFactors.Add(TemperatureUnit.Celsius, 1.0);
            ConversionFactors.Add(MassUnit.Gram, 1000.0);
            ConversionFactors.Add(MassUnit.Kilogram, 1.0);
            ConversionFactors.Add(MassUnit.LongTon, 0.0009842065276110606);
            ConversionFactors.Add(MassUnit.Ounce, 35.27396194958041);
            ConversionFactors.Add(MassUnit.Pound, 2.204622621848776);
            ConversionFactors.Add(MassUnit.ShortTon, 0.0011023113109244);
            ConversionFactors.Add(MassUnit.Ton, 0.001);
            ConversionFactors.Add(PressureUnit.Bar, 1E-05);
            ConversionFactors.Add(PressureUnit.Pascal, 1.0);
            ConversionFactors.Add(PressureUnit.PoundPerSquareInch, 0.0001450377438972831);
            ConversionFactors.Add(VolumeUnit.Barrel, 0.0062898107704321);
            ConversionFactors.Add(VolumeUnit.CubicCentimeter, 1000.0);
            ConversionFactors.Add(VolumeUnit.CubicFoot, 0.0353146667214886);
            ConversionFactors.Add(VolumeUnit.CubicInch, 61.02374409473228);
            ConversionFactors.Add(VolumeUnit.CubicMeter, 0.001);
            ConversionFactors.Add(VolumeUnit.FluidOunce, 33.814022701843);
            ConversionFactors.Add(VolumeUnit.Gallon, 0.2641720523581484);
            ConversionFactors.Add(VolumeUnit.Liter, 1.0);
            ConversionFactors.Add(VolumeUnit.Pint, 2.113376418865187);
            ConversionFactors.Add(VolumeUnit.Quart, 1.056688209432594);
        }
    }
}
