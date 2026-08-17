// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ElsysHumidityPayloadDecoder.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A payload decoder for the Elsys Ers Eye humidity sensor.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace SensorsPayloadDecoder.Elsys.ErsEye;

/// <summary>
///     A payload decoder for the Elsys Ers Eye humidity sensor.
/// </summary>
public class ElsysHumidityPayloadDecoder
{
    /// <summary>
    ///     Decodes the payload.
    /// </summary>
    /// <param name="payload">The payload to decode as <see cref="T:byte{}" />.</param>
    /// <returns>A <see cref="MessageResult" /> that contains all the information of the message depending on the message type.</returns>
    public static MessageResult DecodePayload(byte[] payload)
    {
        if (payload is null || payload.Length == 0)
        {
            throw new ArgumentNullException(nameof(payload), "The payload was null.");
        }

        if (!BitConverter.IsLittleEndian)
        {
            Array.Reverse(payload);
        }

        return DecodeElsysPayload(payload);
    }

    /// <summary>
    ///     Converts the 16 bit binary value to a signed <c>int</c>.
    /// </summary>
    /// <param name="bin">The binary value.</param>
    /// <returns>The corresponding signed <c>int</c> value.</returns>
    private static int Bin16ToDecimal(int bin)
    {
        var num = bin & 0xFFFF;

        if ((0x8000 & num) > 0)
        {
            num = -(0x010000 - num);
        }

        return num;
    }

    /// <summary>
    ///     Converts the 8 bit binary value to a signed <c>int</c>.
    /// </summary>
    /// <param name="bin">The binary value.</param>
    /// <returns>The corresponding signed <c>int</c> value.</returns>
    private static int Bin8ToDecimal(int bin)
    {
        var num = bin & 0xFF;

        if ((0x80 & num) > 0)
        {
            num = -(0x0100 - num);
        }

        return num;
    }

    /// <summary>
    ///     Decodes the Elsys Ers Eye humidity sensor payload internally.
    /// </summary>
    /// <param name="data">The payload to decode as <see cref="T:byte{}" />.</param>
    /// <returns>A <see cref="MessageResult" /> that contains all the information of the message depending on the message type.</returns>
    private static MessageResult DecodeElsysPayload(IReadOnlyList<byte> data)
    {
        var result = new MessageResult();
        for (var i = 0; i < data.Count; i++)
        {
            switch (data[i])
            {
                case Constants.TemperatureType: // Temperature value.
                    EnsureValueBytesAvailable(data, i, 2);
                    var temperature = (data[i + 1] << 8) | data[i + 2];
                    temperature = Bin16ToDecimal(temperature);
                    result.Temperature = (double)temperature / 10;
                    i += 2;
                    break;

                case Constants.HumidityType: // Humidity value.
                    EnsureValueBytesAvailable(data, i, 1);
                    var rh = data[i + 1];
                    result.Humidity = rh;
                    i += 1;
                    break;

                case Constants.AccelerationType: // Acceleration value.
                    EnsureValueBytesAvailable(data, i, 3);
                    result.Acceleration.X = Bin8ToDecimal(data[i + 1]);
                    result.Acceleration.Y = Bin8ToDecimal(data[i + 2]);
                    result.Acceleration.Z = Bin8ToDecimal(data[i + 3]);
                    i += 3;
                    break;

                case Constants.LightType: // Light value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.Light = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.MotionType: // Motion sensor (PIR) value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.Motion = data[i + 1];
                    i += 1;
                    break;

                case Constants.C02Type: // CO2 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.Co2 = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.VddType: // Battery level value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.Vdd = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.Analog1Type: // Analog input 1 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.AnalogInput1 = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.GpsType: // GPS coordinate value.
                    EnsureValueBytesAvailable(data, i, 6);
                    result.GpsCoordinate.Latitude = (data[i + 1] << 16) | (data[i + 2] << 8) | data[i + 3];
                    result.GpsCoordinate.Longitude = (data[i + 4] << 16) | (data[i + 5] << 8) | data[i + 6];
                    i += 6;
                    break;

                case Constants.Pulse1Type: // Pulse input 1 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.PulseInput1 = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.Pulse1AbsoluteType: // Pulse input 1 absolute value.
                    EnsureValueBytesAvailable(data, i, 4);
                    var pulseAbs = (data[i + 1] << 24) | (data[i + 2] << 16) | (data[i + 3] << 8) | data[i + 4];
                    result.PulseInput1Absolute = pulseAbs;
                    i += 4;
                    break;

                case Constants.Temperature1Type: // External temperature value.
                    EnsureValueBytesAvailable(data, i, 2);
                    var extTemp = (data[i + 1] << 8) | data[i + 2];
                    extTemp = Bin16ToDecimal(extTemp);
                    result.ExternalTemperature1 = (double)extTemp / 10;
                    i += 2;
                    break;

                case Constants.DigitalInput1Type: // Digital input value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.Digital1Input = data[i + 1];
                    i += 1;
                    break;

                case Constants.DistanceType: // Distance sensor input value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.Distance = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.AccMotionType: // Acc motion value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.AccMotion = data[i + 1];
                    i += 1;
                    break;

                case Constants.IrTemperatureType: // IR temperature value.
                    EnsureValueBytesAvailable(data, i, 4);
                    var internalTemperature = (data[i + 1] << 8) | data[i + 2];
                    internalTemperature = Bin16ToDecimal(internalTemperature);
                    var externalTemperature = (data[i + 3] << 8) | data[i + 4];
                    externalTemperature = Bin16ToDecimal(externalTemperature);
                    result.IrTemperature.InternalTemperature = (double)internalTemperature / 10;
                    result.IrTemperature.ExternalTemperature = (double)externalTemperature / 10;
                    i += 4;
                    break;

                case Constants.OccupancyType: // Body occupancy value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.Occupancy = data[i + 1];
                    i += 1;
                    break;

                case Constants.WaterleakType: // Water leak value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.Waterleak = data[i + 1];
                    i += 1;
                    break;

                case Constants.GridEyeType: // Grideye data value.
                    EnsureValueBytesAvailable(data, i, 65);
                    i += 65;
                    break;

                case Constants.PressureType: // External Pressure value.
                    EnsureValueBytesAvailable(data, i, 4);
                    var temp = (data[i + 1] << 24) | (data[i + 2] << 16) | (data[i + 3] << 8) | data[i + 4];
                    result.ExternalPressure = (double)temp / 1000;
                    i += 4;
                    break;

                case Constants.SoundType: // Sound value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.Sound.SoundPeak = data[i + 1];
                    result.Sound.SoundAverage = data[i + 2];
                    i += 2;
                    break;

                case Constants.Pulse2Type: // Pulse input 2 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.PulseInput2 = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.Pulse2AbsoluteType: // Pulse input 2 absolute value.
                    EnsureValueBytesAvailable(data, i, 4);
                    result.PulseInput2Absolute =
                        (data[i + 1] << 24) | (data[i + 2] << 16) | (data[i + 3] << 8) | data[i + 4];
                    i += 4;
                    break;

                case Constants.Analog2Type: // Analog input 2 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    result.AnalogInput2 = (data[i + 1] << 8) | data[i + 2];
                    i += 2;
                    break;

                case Constants.Temperature2Type: // External temperature 2 value.
                    EnsureValueBytesAvailable(data, i, 2);
                    var externalTemperature2 = (data[i + 1] << 8) | data[i + 2];
                    externalTemperature2 = Bin16ToDecimal(externalTemperature2);
                    result.ExternalTemperature2 = (double)externalTemperature2 / 10;
                    i += 2;
                    break;
                case Constants.DigitalInput2Type: // Digital input 2 value.
                    EnsureValueBytesAvailable(data, i, 1);
                    result.Digital2Input = data[i + 1];
                    i += 1;
                    break;

                default: // Something is wrong with the data.
                    i = data.Count;
                    break;
            }
        }

        return result;
    }

    /// <summary>
    ///     Ensures that the value bytes belonging to a type byte are really part of the payload. The vendor decoder
    ///     <c>doc/Elsys/Elsys-Decoder.js</c> needs no such check, because a read behind the end of a JavaScript array yields
    ///     <c>undefined</c> and decodes to zero without a word. In C# the same read throws an
    ///     <see cref="IndexOutOfRangeException" />, which says nothing about the actual problem.
    /// </summary>
    /// <param name="data">The payload to check as <see cref="T:byte{}" />.</param>
    /// <param name="typeIndex">The index of the type byte.</param>
    /// <param name="valueBytes">The number of value bytes that the type reads behind its type byte.</param>
    /// <exception cref="Exception">Thrown if the payload ends before the last value byte.</exception>
    private static void EnsureValueBytesAvailable(IReadOnlyList<byte> data, int typeIndex, int valueBytes)
    {
        if (typeIndex + valueBytes < data.Count)
        {
            return;
        }

        throw new Exception(
            $"The payload is truncated. The type 0x{data[typeIndex]:X2} at index {typeIndex} reads up to index {typeIndex + valueBytes}, but the payload is only {data.Count} bytes long.");
    }
}
