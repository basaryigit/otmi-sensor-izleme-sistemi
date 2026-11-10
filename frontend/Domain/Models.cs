namespace otmi_arayuz.Domain;

public sealed class Room
{
    public int id { get; set; }
    public string oda_adi { get; set; } = string.Empty;
    public string konum { get; set; } = string.Empty;
}

public sealed class SensorData
{
    public int room_id { get; set; }
    public string oda_adi { get; set; } = string.Empty;
    public int? sensor_log_id { get; set; }
    public DateTime? timestamp { get; set; }
    public string konum { get; set; } = string.Empty;
    public double? sicaklik { get; set; }
    public double? nem { get; set; }
    public int? mq2_analog { get; set; }
    public string mq2_durum { get; set; } = string.Empty;
    public int? mq8_analog { get; set; }
    public string mq8_durum { get; set; } = string.Empty;
    public DateTime? son_veri_zamani { get; set; }
    public double? sensor_age_seconds { get; set; }
    public double? live_age_seconds { get; set; }
    public string baglanti_durumu { get; set; } = string.Empty;
    public bool? veri_guncel { get; set; }
    public bool sensor_aktif { get; set; }
    public bool? tehlikeli { get; set; }
}

public sealed class SensorLog
{
    public int id { get; set; }
    public DateTime? timestamp { get; set; }
    public string konum { get; set; } = string.Empty;
    public string oda { get; set; } = string.Empty;
    public double? sicaklik { get; set; }
    public double? nem { get; set; }
    public int? mq2_analog { get; set; }
    public string mq2_durum { get; set; } = string.Empty;
    public int? mq8_analog { get; set; }
    public string mq8_durum { get; set; } = string.Empty;
}

public sealed class ThresholdSettings
{
    public double sicaklik_ust_sinir { get; set; }
    public double nem_ust_sinir { get; set; }
    public int mq2_analog_ust_sinir { get; set; }
    public int mq8_analog_ust_sinir { get; set; }
}
