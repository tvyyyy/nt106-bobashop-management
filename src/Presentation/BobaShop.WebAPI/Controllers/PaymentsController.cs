using System.Collections.Concurrent;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace BobaShop.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IConfiguration _config;
    private static readonly ConcurrentDictionary<long, bool> _paidOrders = new();

    public PaymentsController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("create-qr")]
    public IActionResult CreateQr([FromBody] CreateVietQrRequest request)
    {
        string bankId = (_config["VietQR:BankId"] ?? "MB").Trim().ToUpperInvariant();
        string accountNo = (_config["VietQR:AccountNo"] ?? "0339199451").Trim();
        string accountName = (_config["VietQR:AccountName"] ?? "NGUYEN NGOC KIM NGAN").Trim();

        long orderCode = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        int amount = Math.Max(1000, request.Amount);
        string description = $"TT DON {request.OrderId}";

        string bankBin = ResolveBankBin(bankId);
        string qrPayload = BuildVietQrPayload(bankBin, accountNo, amount, description);

        _paidOrders[orderCode] = false;

        return Ok(new
        {
            orderCode,
            qrCode = qrPayload,
            bankId,
            accountNumber = accountNo,
            accountName,
            amount,
            description
        });
    }

    [HttpGet("status/{orderCode:long}")]
    public IActionResult CheckPaymentStatus(long orderCode)
    {
        bool isPaid = _paidOrders.TryGetValue(orderCode, out var paid) && paid;
        return Ok(new { status = isPaid ? "PAID" : "PENDING", isPaid });
    }

    [HttpPost("confirm/{orderCode:long}")]
    public IActionResult ConfirmPayment(long orderCode)
    {
        _paidOrders[orderCode] = true;
        return Ok(new { status = "PAID", isPaid = true });
    }

    private static string ResolveBankBin(string bankId) => bankId switch
    {
        "MB" or "MBBANK" => "970422",
        "VCB" or "VIETCOMBANK" => "970436",
        "TCB" or "TECHCOMBANK" => "970407",
        "BIDV" => "970418",
        "ICB" or "VIETINBANK" => "970415",
        "ACB" => "970416",
        "VPB" or "VPBANK" => "970432",
        "TPB" or "TPBANK" => "970423",
        "STB" or "SACOMBANK" => "970403",
        "SHB" => "970443",
        "AGRI" or "AGRIBANK" => "970405",
        _ => "970422"
    };

    // Đóng gói chuỗi chuẩn EMVCo VietQR (Napas 247)
    private static string BuildVietQrPayload(string bankBin, string accountNo, int amount, string description)
    {
        static string Tlv(string id, string value) => $"{id}{value.Length:D2}{value}";

        string beneficiary = Tlv("00", bankBin) + Tlv("01", accountNo);
        string merchantAccount = Tlv("00", "A000000727") + Tlv("01", beneficiary) + Tlv("02", "QRIBFTTA");
        string additionalData = Tlv("08", description);

        string raw =
            Tlv("00", "01") +
            Tlv("01", "12") +
            Tlv("38", merchantAccount) +
            Tlv("53", "704") +
            Tlv("54", amount.ToString()) +
            Tlv("58", "VN") +
            Tlv("62", additionalData) +
            "6304";

        string crc = ComputeCrc16Ccitt(raw);
        return raw + crc;
    }

    private static string ComputeCrc16Ccitt(string input)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in Encoding.ASCII.GetBytes(input))
        {
            crc ^= (ushort)(b << 8);
            for (int i = 0; i < 8; i++)
            {
                crc = (crc & 0x8000) != 0 ? (ushort)((crc << 1) ^ 0x1021) : (ushort)(crc << 1);
            }
        }
        return crc.ToString("X4");
    }
}

public record CreateVietQrRequest(int OrderId, int Amount);