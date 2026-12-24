using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PointOfSaleInformation
{
    [JsonProperty("terminalId")]
    public string? TerminalId { get; set; }

    [JsonProperty("terminalSerialNumber")]
    public string? TerminalSerialNumber { get; set; }

    [JsonProperty("cardholderVerificationMethodUsed")]
    public long? CardholderVerificationMethodUsed { get; set; }

    [JsonProperty("laneNumber")]
    public string? LaneNumber { get; set; }

    [JsonProperty("catLevel")]
    public long? CatLevel { get; set; }

    [JsonProperty("entryMode")]
    public string? EntryMode { get; set; }

    [JsonProperty("terminalCapability")]
    public long? TerminalCapability { get; set; }

    [JsonProperty("operatingEnvironment")]
    public string? OperatingEnvironment { get; set; }

    [JsonProperty("emv")]
    public Emv? Emv { get; set; }

    [JsonProperty("amexCapnData")]
    public string? AmexCapnData { get; set; }

    [JsonProperty("trackData")]
    public string? TrackData { get; set; }

    [JsonProperty("storeAndForwardIndicator")]
    public string? StoreAndForwardIndicator { get; set; }

    [JsonProperty("cardholderVerificationMethod")]
    public List<string>? CardholderVerificationMethod { get; set; }

    [JsonProperty("terminalCategory")]
    public string? TerminalCategory { get; set; }

    [JsonProperty("terminalInputCapability")]
    public List<string>? TerminalInputCapability { get; set; }

    [JsonProperty("terminalCardCaptureCapability")]
    public string? TerminalCardCaptureCapability { get; set; }

    [JsonProperty("terminalOutputCapability")]
    public string? TerminalOutputCapability { get; set; }

    [JsonProperty("terminalPinCapability")]
    public long? TerminalPinCapability { get; set; }

    [JsonProperty("pinEntrySolution")]
    public string? PinEntrySolution { get; set; }

    [JsonProperty("deviceId")]
    public string? DeviceId { get; set; }

    [JsonProperty("pinBlockEncodingFormat")]
    public long? PinBlockEncodingFormat { get; set; }

    [JsonProperty("encryptedPin")]
    public string? EncryptedPin { get; set; }

    [JsonProperty("encryptedKeySerialNumber")]
    public string? EncryptedKeySerialNumber { get; set; }

    [JsonProperty("encryptedKeyId")]
    public string? EncryptedKeyId { get; set; }

    [JsonProperty("partnerSdkVersion")]
    public string? PartnerSdkVersion { get; set; }

    [JsonProperty("emvApplicationIdentifierAndDedicatedFileName")]
    public string? EmvApplicationIdentifierAndDedicatedFileName { get; set; }

    [JsonProperty("terminalCompliance")]
    public string? TerminalCompliance { get; set; }

    [JsonProperty("isDedicatedHardwareTerminal")]
    public string? IsDedicatedHardwareTerminal { get; set; }

    [JsonProperty("terminalModel")]
    public string? TerminalModel { get; set; }

    [JsonProperty("terminalMake")]
    public string? TerminalMake { get; set; }

    [JsonProperty("serviceCode")]
    public string? ServiceCode { get; set; }
}
