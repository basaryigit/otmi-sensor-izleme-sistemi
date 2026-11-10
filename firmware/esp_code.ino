#include <WiFi.h>
#include "DHT.h"
#include "secrets.h"

// ================== WIFI MOD SEÇİMİ ==================
//#define WIFI_MODE_AP1
#define WIFI_MODE_STA1

// ================== AYARLAR ==================
#define TCP_PORT    1201
#define ODA_NUMBER  0
#define ODA_ISMI "KIRIKKALE//ODA_KOMPRESOR_AP"

IPAddress local_IP(192, 168, 200, 100 + ODA_NUMBER);
IPAddress gateway(192, 168, 200, 1);
IPAddress subnet(255, 255, 255, 0);

// ================== DHT ==================
#define DHT_PIN     25
#define DHT_TYPE    DHT21
DHT dht(DHT_PIN, DHT_TYPE);

// ================== MQ ==================
#define MQ2_ANALOG_PIN   32
#define MQ8_ANALOG_PIN   33
#define MQ2_DIGITAL_PIN  26
#define MQ8_DIGITAL_PIN  27

// ================== GLOBAL ==================
//WiFiServer server(TCP_PORT);
WiFiClient client;
const char* server_ip = SERVER_IP;

// ================== PAYLAŞILAN VERİ ==================
struct SensorData {
  float temperature = 0;
  float humidity = 0;
  int mq2Analog = 0;
  int mq8Analog = 0;
  int mq2Digital = 0;
  int mq8Digital = 0;
};

SensorData sharedData;

// ================== DHT HATA SAYACI ==================
int dhtErrorCount = 0;

// =====================================================
//                  WIFI BAŞLATMA
// =====================================================
void startWiFi() {
  WiFi.setSleep(false); // ESP32 WiFi sleep kapalı

#ifdef WIFI_MODE_AP1
  Serial.println("Mode: ACCESS POINT");
  WiFi.mode(WIFI_AP);
  WiFi.softAPConfig(local_IP, gateway, subnet);

  if (WiFi.softAP(WIFI_SSID, WIFI_PASS)) {
    Serial.print("AP IP: ");
    Serial.println(WiFi.softAPIP());
  } else {
    Serial.println("AP başlatılamadı!");
  }
#endif

#ifdef WIFI_MODE_STA1
  Serial.println("Mode: STATION");
  WiFi.mode(WIFI_STA);
  WiFi.begin(WIFI_SSID, WIFI_PASS);

  int retry = 0;
  while (WiFi.status() != WL_CONNECTED && retry < 40) { // 20 saniye max bekleme
    Serial.print(".");
    delay(500);
    retry++;
  }

  if (WiFi.status() == WL_CONNECTED) {
    Serial.println("\nSTA Connected");
    Serial.print("STA IP: ");
    Serial.println(WiFi.localIP());
  } else {
    Serial.println("\nWiFi bağlanamadı!");
  }
#endif

  //server.begin();
  //Serial.println("TCP Server başlatıldı");
}

// =====================================================
//         WIFI KONTROL (STA MODU İÇİN)
// =====================================================
void checkWiFi() {
#ifdef WIFI_MODE_STA1
  if (WiFi.status() != WL_CONNECTED) {
    Serial.println("WiFi bağlantısı koptu, tekrar bağlanılıyor...");
    WiFi.disconnect();
    WiFi.begin(WIFI_SSID, WIFI_PASS);
    int retry = 0;
    while (WiFi.status() != WL_CONNECTED && retry < 40) { // 20 saniye max bekleme
      delay(500);
      Serial.print(".");
      retry++;
    }
    if (WiFi.status() == WL_CONNECTED) {
      Serial.println("\nWiFi tekrar bağlandı!");
    } else {
      Serial.println("\nWiFi bağlanamadı!");
    }
  }
#endif
}

// =====================================================
//                  SENSOR OKUMA
// =====================================================
void readSensors() {
  float t = dht.readTemperature();
  float h = dht.readHumidity();

  if (!isnan(t) && !isnan(h)) {
      sharedData.temperature = t;
      sharedData.humidity = h;
      dhtErrorCount = 0;
  } else {
      dhtErrorCount++;
      Serial.println("DHT read error!");

      if (dhtErrorCount >= 10) {

          String errorMsg =  ODA_ISMI + String(ODA_NUMBER) + "//ERROR:DHT_FAIL_RESET";

          // TCP'ye gönder
          if (client && client.connected()) {
              client.println(errorMsg);
              client.flush();   // Buffer'ı zorla gönder
          }

          // Seri porta yaz
          Serial.println(errorMsg);
          Serial.println("Sistem 3 saniye sonra resetlenecek...");

          delay(3000);   // Mesajın gitmesi için bekleme
          ESP.restart();
      }
  }

  sharedData.mq2Analog  = analogRead(MQ2_ANALOG_PIN);
  sharedData.mq8Analog  = analogRead(MQ8_ANALOG_PIN);
  sharedData.mq2Digital = digitalRead(MQ2_DIGITAL_PIN);
  sharedData.mq8Digital = digitalRead(MQ8_DIGITAL_PIN);
}


// =====================================================
//                  TCP + SERIAL GÖNDERİM
// =====================================================
void sendData() {
  if (!client.connected()) {
    Serial.print("Python sunucusuna baglaniliyor: ");
    Serial.println(server_ip);

    if (!client.connect(server_ip, TCP_PORT)) {
      Serial.println("Bağlantı BAŞARISIZ! Veri gönderilemedi.");
      return; // Bağlanamazsa fonksiyonu durdur, veriyi göndermeyi deneme
    }
  }

  String mq2Status = (sharedData.mq2Digital == LOW) ? "GAS_DETECTED" : "NO_GAS";
  String mq8Status = (sharedData.mq8Digital == LOW) ? "H2_DETECTED" : "NO_GAS";

  String message =
    ODA_ISMI + String(ODA_NUMBER) +
    "//T:" + String(sharedData.temperature, 1) +
    "//H:" + String(sharedData.humidity, 1) +
    "//MQ2A:" + String(sharedData.mq2Analog) +
    "//MQ2D:" + mq2Status +
    "//MQ8A:" + String(sharedData.mq8Analog) +
    "//MQ8D:" + mq8Status;

  // Sunucuya gönder
  if (client.connected()) {
    client.println(message);
  }
  Serial.println(message);
}

// =====================================================
void setup() {
  Serial.begin(115200);
  delay(1000);
  Serial.println("Sistem basliyor...");

  pinMode(MQ2_ANALOG_PIN, INPUT);
  pinMode(MQ8_ANALOG_PIN, INPUT);
  pinMode(MQ2_DIGITAL_PIN, INPUT);
  pinMode(MQ8_DIGITAL_PIN, INPUT);

  analogReadResolution(12);
  analogSetAttenuation(ADC_11db);

  dht.begin();
  delay(100);

  startWiFi();
}

// =====================================================
void loop() {
  checkWiFi();   // WiFi koparsa tekrar bağlan
  readSensors();
  sendData();

  delay(5000); // 5 saniye aralık
}
