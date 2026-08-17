// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BasicDecodingTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   This class provides some basic tests for the <see cref="ElsysHumidityPayloadDecoder" />'s
//   DownlinkConfirmableConfigurationMessage.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace SensorsPayloadDecoder.Elsys.ErsEye.Tests;

/// <summary>
///     This class provides some basic tests for the <see cref="ElsysHumidityPayloadDecoder" />'s
///     DownlinkConfirmableConfigurationMessage.
/// </summary>
[TestClass]
public class BasicDecodingTests
{
    /// <summary>
    ///     Tests the decoder with a message containing the external pressure. 101325 Pa are 101.325 hPa, so the fraction must
    ///     survive the division.
    /// </summary>
    [TestMethod]
    public void TestExternalPressure()
    {
        var data = new byte[] { 0x14, 0x00, 0x01, 0x8B, 0xCD };
        var result = ElsysHumidityPayloadDecoder.DecodePayload(data);
        Assert.IsNotNull(result.ExternalPressure);
        Assert.AreEqual(101.325, result.ExternalPressure);
    }

    /// <summary>
    ///     Tests the decoder with a message containing both external temperatures, a positive and a negative one, each with a
    ///     fraction.
    /// </summary>
    [TestMethod]
    public void TestExternalTemperatures()
    {
        var data = new byte[] { 0x0C, 0x00, 0xEA, 0x19, 0xFF, 0x16 };
        var result = ElsysHumidityPayloadDecoder.DecodePayload(data);
        Assert.IsNotNull(result.ExternalTemperature1);
        Assert.AreEqual(23.4, result.ExternalTemperature1);
        Assert.IsNotNull(result.ExternalTemperature2);
        Assert.AreEqual(-23.4, result.ExternalTemperature2);
    }

    /// <summary>
    ///     Tests the decoder with a message containing the IR (infrared) temperatures, a positive internal and a negative
    ///     external one, each with a fraction.
    /// </summary>
    [TestMethod]
    public void TestInfraredTemperature()
    {
        var data = new byte[] { 0x10, 0x00, 0xEA, 0xFF, 0x16 };
        var result = ElsysHumidityPayloadDecoder.DecodePayload(data);
        Assert.IsNotNull(result.IrTemperature.InternalTemperature);
        Assert.AreEqual(23.4, result.IrTemperature.InternalTemperature);
        Assert.IsNotNull(result.IrTemperature.ExternalTemperature);
        Assert.AreEqual(-23.4, result.IrTemperature.ExternalTemperature);
    }

    /// <summary>
    ///     Tests the decoder with a message containing motion and occupancy.
    /// </summary>
    [TestMethod]
    public void TestMotionOccupancy()
    {
        var data = new byte[] { 0x05, 0x01, 0x11, 0x01 };
        var result = ElsysHumidityPayloadDecoder.DecodePayload(data);
        Assert.IsNotNull(result.Motion);
        Assert.AreEqual(1, result.Motion);
        Assert.IsNotNull(result.Occupancy);
        Assert.AreEqual(1, result.Occupancy);
    }

    /// <summary>
    ///     Tests the decoder with a message containing temperature, humidity, light, motion, VDD and occupancy.
    /// </summary>
    [TestMethod]
    public void TestTemperatureHumidityLightMotionVddAndOccupancy()
    {
        var data = new byte[] { 0x01, 0x01, 0x16, 0x02, 0x29, 0x04, 0x00, 0x2C, 0x05, 0x05, 0x07, 0x0F, 0xDC, 0x11, 0x01 };
        var result = ElsysHumidityPayloadDecoder.DecodePayload(data);
        Assert.IsNotNull(result.Temperature);
        Assert.AreEqual(27.8, result.Temperature);
        Assert.IsNotNull(result.Humidity);
        Assert.AreEqual(41, result.Humidity);
        Assert.IsNotNull(result.Light);
        Assert.AreEqual(44, result.Light);
        Assert.IsNotNull(result.Motion);
        Assert.AreEqual(5, result.Motion);
        Assert.IsNotNull(result.Vdd);
        Assert.AreEqual(4060, result.Vdd);
        Assert.IsNotNull(result.Occupancy);
        Assert.AreEqual(1, result.Occupancy);
    }

    /// <summary>
    ///     Tests the decoder with a grid eye type that is not followed by its 65 data bytes.
    /// </summary>
    [TestMethod]
    public void TestTruncatedGridEyeFrame()
    {
        var data = new byte[] { 0x13, 0x00 };

        var exception = Assert.ThrowsExactly<Exception>(() => ElsysHumidityPayloadDecoder.DecodePayload(data));
        Assert.AreEqual(
            "The payload is truncated. The type 0x13 at index 0 reads up to index 65, but the payload is only 2 bytes long.",
            exception.Message);
    }

    /// <summary>
    ///     Tests the decoder with a temperature type that is followed by one instead of two value bytes.
    /// </summary>
    [TestMethod]
    public void TestTruncatedTemperatureValue()
    {
        var data = new byte[] { 0x01, 0x01 };

        var exception = Assert.ThrowsExactly<Exception>(() => ElsysHumidityPayloadDecoder.DecodePayload(data));
        Assert.AreEqual(
            "The payload is truncated. The type 0x01 at index 0 reads up to index 2, but the payload is only 2 bytes long.",
            exception.Message);
    }

    /// <summary>
    ///     Tests the decoder with a payload whose last byte is a type byte, so its value is missing completely.
    /// </summary>
    [TestMethod]
    public void TestTruncatedTypeByteAtTheEnd()
    {
        var data = new byte[] { 0x05, 0x01, 0x11 };

        var exception = Assert.ThrowsExactly<Exception>(() => ElsysHumidityPayloadDecoder.DecodePayload(data));
        Assert.AreEqual(
            "The payload is truncated. The type 0x11 at index 2 reads up to index 3, but the payload is only 3 bytes long.",
            exception.Message);
    }
}
