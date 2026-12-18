# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

* **Proje Başlığı:** Veteriner Kliniği Randevu ve Hasta Takip Sistemi
* **Ad Soyad:** Cemre Ezer
* **Öğrenci Numarası:** B241200016
* **Ders Grubu:** 1. Öğretim A Grubu
* **GitHub Deposu:** https://github.com/cemreEzer/VeterinerKlinik

---

## 1. Proje Hakkında

Bu proje, Web Programlama dersi kapsamında **ASP.NET Core MVC (.NET 10)** ile geliştirilmiş bir
**Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir.

Sistem; veteriner kliniklerinin hizmetlerini, veteriner hekimlerin uzmanlık alanlarını ve çalışma
programlarını, evcil hayvanların muayene ve aşı geçmişini ve hayvan sahiplerinin randevularını
tek bir panelden yönetmeyi sağlar.

Uygulamanın öne çıkan özelliği, iş kurallarını bir yapay zekâ asistanının çağırabileceği araçlar
olarak sunan bir **MCP (Model Context Protocol) sunucusu** içermesidir. Böylece bir hayvan sahibi,
"Mamuk'un bir sonraki aşısı ne zaman?" gibi bir soruyu yapay zekâ asistanına sorduğunda cevap
doğrudan bu uygulamadan alınır.

---

## 2. Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Dil / Çatı | C#, ASP.NET Core MVC, .NET 10 |
| Veritabanı | Microsoft SQL Server |
| ORM | Entity Framework Core (Code First + Migration), LINQ |
| Kimlik / Yetkilendirme | ASP.NET Core Identity (rol tabanlı) |
| Yapay Zekâ Entegrasyonu | ModelContextProtocol.AspNetCore (MCP C# SDK) |
| Arayüz | HTML5, CSS3, JavaScript, jQuery, Bootstrap 5 |
| API | ASP.NET Core Web API denetleyicileri + DTO |

---

## 3. Özellikler

### 3.1 Klinik Yönetimi
- Klinik ekleme, listeleme, düzenleme ve silme (CRUD).
- Klinik adı, adresi, telefonu ve çalışma saatleri.
- Kliniğe bağlı hizmet ve veteriner sayılarının kart üzerinde gösterimi.
- Tek veya çoklu klinik desteği (bu projede tek klinik kullanımı yeterlidir).

### 3.2 Veteriner Hekim Yönetimi
- Veteriner ekleme, listeleme, düzenleme ve silme (CRUD).
- Uzmanlık alanı, telefon, e-posta ve bağlı klinik bilgisi.
- Çalışma günleri (1 = Pazartesi … 7 = Pazar) ve çalışma saat aralığı.
- Veterinerin verebileceği hizmetlerin atanması (çoktan-çoğa ilişki).
- Veteriner için kullanıcı hesabı oluşturma (Veterinarian rolü).

### 3.3 Hayvan Sahibi ve Evcil Hayvan
- Üye kayıt / giriş / çıkış.
- Bir sahibin birden fazla evcil hayvan kaydı.
- Tür, ırk, doğum tarihi, ağırlık ve isteğe bağlı fotoğraf yükleme.
- Hayvanların yalnızca sahibi (veya Admin) tarafından görüntülenip düzenlenebilmesi.

### 3.4 Aşı Kayıtları
- Aşı adı, uygulama tarihi ve sonraki doz tarihi ile CRUD.
- Admin tüm aşı kayıtlarını, üye yalnızca kendi hayvanlarının kayıtlarını görür.
- Yaklaşan ve tarihi geçen dozlar için görsel uyarılar.

### 3.5 Randevu Sistemi
- Hayvan, hizmet ve veteriner seçimi.
- Randevu formunda tarih seçildiğinde, `GET /api/availability/times` ucu üzerinden
  **uygun saatler canlı olarak listelenir**; seçilen saat forma otomatik aktarılır.
- Hizmet süresinin çakışma hesabına dahil edilmesi.
- Veterinerin çalışma günü/saati ve mevcut randevularına göre uygunluk kontrolü.
- Yeni randevunun varsayılan durumu **Bekliyor**.
- Admin veya ilgili veterinerin randevuyu **onaylama / reddetme** işlemi.
- Onaylanan randevu için veterinerin **muayene notu** girmesi ve randevuyu **Tamamlandı** olarak işaretlemesi.
- Rol bazlı görünürlük:
  - Admin → tüm randevular
  - Veteriner → yalnızca kendisine atanmış randevular
  - Üye → yalnızca kendi hayvanlarının randevuları

### 3.6 REST API
- DTO döndüren, LINQ ile filtreleme yapan birden fazla uç nokta.
- Uygun HTTP durum kodları (200, 201, 400, 403, 404, 401).
- API isteklerinde çerez yönlendirmesi yerine 401/403 döndürülür.

### 3.7 MCP Sunucusu
- En az üç araç (bu projede dört araç) sunar; en az biri veri yazar.
- MVC sayfaları, REST API ve MCP **aynı servis katmanını** (iş kurallarını) kullanır.
- MCP ucu API anahtarı + kullanıcı e-postası ile yetkilendirilir; araçlar yalnızca ilgili kullanıcının verisini döndürür.

### 3.8 Güvenlik / Yetkilendirme
- Üç rol: **Admin**, **Veterinarian**, **Member**.
- Rol bazlı erişim (`[Authorize(Roles = ...)]`).
- IDOR koruması: üye, URL'deki id'yi değiştirerek başka bir üyenin hayvanına/randevusuna erişemez.
- Tüm form işlemlerinde anti-forgery token.
- İstemci tarafı (jQuery validation) + sunucu tarafı (DataAnnotations) doğrulama.
- Fotoğraf yüklemede boyut ve uzantı kontrolü.

### 3.9 Kontrol Panelleri ve Rapor Sayfası
- **Admin paneli:** toplam hayvan, veteriner, hizmet, günlük/bekleyen randevu ve yaklaşan aşı
  sayıları, son işlemler ve hızlı erişim alanları — tümü gerçek veritabanından.
- **Veteriner paneli:** bugünkü randevular, bekleyen onaylar (onayla/reddet), hasta hayvanlar,
  son muayene notları, hasta aşı geçmişi ve çalışma takvimi — gerçek verilerle.
- **Üye paneli:** hayvanlarım, yaklaşan randevular, onay bekleyen/tamamlanan sayıları,
  aşı takvimi ve sağlık geçmişi — gerçek verilerle.
- **Rapor sayfası (`/Reports`, yalnızca Admin):** hizmet bazlı randevu sayısı ve ciro;
  REST API ile aynı `ReportingService` iş kuralını kullanır.

---

## 4. Kullanıcı Rolleri

| Rol | Yetkiler |
|---|---|
| **Admin** | Tüm klinik, veteriner, hizmet, hayvan, aşı ve randevu kayıtlarını yönetir; randevuları onaylar/reddeder. |
| **Veterinarian** | Yalnızca kendisine atanmış randevuları görür; onaylar/reddeder; muayene notu girer. |
| **Member** | Kendi hayvanlarını ve randevularını yönetir; kendi hayvanlarının aşılarını görür; randevu talebi oluşturur. |

**Ödevde istenen demo Admin hesabı:** `b241200016@sakarya.edu.tr`

> Hesap, uygulama ilk çalıştığında otomatik olarak oluşturulur. Parola, güvenlik gereği bu
> depoda yazılı değildir; teslim sırasında ayrıca bildirilir. Normal kullanıcı kayıtlarında
> ASP.NET Core Identity'nin güçlü parola politikası geçerlidir. Yalnızca bu hesap `Admin`
> rolüne sahiptir.

---

## 5. Veritabanı Modeli ve ER Diyagramı

### 5.1 Varlıklar

| Varlık | Önemli Alanlar |
|---|---|
| `Clinic` | Id, Name, Address, Phone, WorkingHours |
| `Veterinarian` | Id, FirstName, LastName, Specialization, Phone, Email, IsActive, WorkStartTime, WorkEndTime, WorkingDays, ClinicId, UserId |
| `Service` | Id, Name, Description, DurationMinutes, Price, IsActive, ClinicId |
| `Pet` | Id, Name, Species, Breed, BirthDate, Weight, PhotoPath, OwnerId |
| `VaccineRecord` | Id, VaccineName, ApplicationDate, NextDoseDate, PetId |
| `Appointment` | Id, PetId, VeterinarianId, ServiceId, AppointmentDateTime, DurationMinutes, Price, Status, ExaminationNote |
| `IdentityUser` | ASP.NET Core Identity kullanıcıları (Admin / Veterinarian / Member) |
| `ServiceVeterinarian` | Veteriner ↔ Hizmet çoktan-çoğa ilişki tablosu |

### 5.2 ER Diyagramı (Mermaid)

```mermaid
erDiagram
    Clinic ||--o{ Veterinarian : "istihdam eder"
    Clinic ||--o{ Service : "sunar"
    Veterinarian }o--o{ Service : "hizmet verir"
    AspNetUsers ||--o{ Pet : "sahiptir (OwnerId)"
    AspNetUsers ||--o| Veterinarian : "hesabı vardır (UserId)"
    Pet ||--o{ VaccineRecord : "aşı kayıtları"
    Pet ||--o{ Appointment : "randevuları"
    Veterinarian ||--o{ Appointment : "atar"
    Service ||--o{ Appointment : "içerir"

    Clinic {
        int Id PK
        string Name
        string Address
        string Phone
        string WorkingHours
    }
    Veterinarian {
        int Id PK
        string FirstName
        string LastName
        string Specialization
        string WorkingDays
        time WorkStartTime
        time WorkEndTime
        int ClinicId FK
        string UserId FK
    }
    Service {
        int Id PK
        string Name
        int DurationMinutes
        decimal Price
        bool IsActive
        int ClinicId FK
    }
    Pet {
        int Id PK
        string Name
        string Species
        string Breed
        date BirthDate
        decimal Weight
        string PhotoPath
        string OwnerId FK
    }
    VaccineRecord {
        int Id PK
        string VaccineName
        date ApplicationDate
        date NextDoseDate
        int PetId FK
    }
    Appointment {
        int Id PK
        datetime AppointmentDateTime
        int DurationMinutes
        decimal Price
        string Status
        string ExaminationNote
        int PetId FK
        int VeterinarianId FK
        int ServiceId FK
    }
```

### 5.3 İlişki Notları
- Bir klinik birden fazla veteriner ve hizmete sahiptir.
- Bir veteriner birden fazla hizmet verebilir; bir hizmeti birden fazla veteriner verebilir.
- Bir kullanıcı (üye) birden fazla evcil hayvana sahip olabilir.
- Bir veterinerin en fazla bir kullanıcı hesabı olur (`Veterinarian.UserId`).
- Randevu; hayvan, veteriner ve hizmete bağlıdır. Silme davranışları veri kaybını önlemek için `NoAction` olarak yapılandırılmıştır.
- `Price` ve `Weight` ondalık alanları `decimal(18,2)` hassasiyetindedir.

---

## 6. Kurulum ve Çalıştırma

### 6.1 Gereksinimler
- .NET 10 SDK
- SQL Server (veya SQL Server Express / LocalDB)
- Visual Studio 2022+ (isteğe bağlı) veya `dotnet` CLI

### 6.2 Veritabanı Bağlantısı
`VeterinerKlinik/appsettings.json` içindeki `DefaultConnection` değerini kendi SQL Server
ortamınıza göre ayarlayın. Projede parola içermeyen Windows kimlik doğrulaması kullanılmaktadır:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=VeterinerKlinikDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

> Parola veya API anahtarı depoya eklenmemiştir. Yerel geliştirme ayarları
> `appsettings.Development.json` içinde tutulur ve `.gitignore` ile hariç bırakılmıştır.

### 6.3 Migration ve Çalıştırma

```bash
# Bağımlılıkları yükle
dotnet restore

# Veritabanını migration'lardan oluştur/güncelle
dotnet ef database update

# Uygulamayı çalıştır
dotnet run
```

Uygulama varsayılan olarak `https://localhost:7131` / `http://localhost:5091` adresinde açılır.

İlk çalıştırmada aşağıdakiler otomatik yapılır:
1. `Admin`, `Veterinarian`, `Member` rolleri oluşturulur.
2. Ödevde istenen demo Admin hesabı oluşturulur.

> **Not:** Veritabanı silinmez veya sıfırlanmaz. Yeni migration yalnızca modelde şema değişikliği
> yapıldığında oluşturulmalıdır.

---

## 7. REST API

Tüm API uç noktaları kimlik doğrulaması gerektirir. Tarayıcı oturumu çerezi ile veya (MCP için)
API anahtarı ile erişilebilir. API isteklerinde yetkisiz erişim **401**, yetkisiz rol **403** döner.

### 7.1 Uç Noktalar

| Metot | Yol | Yetki | Açıklama |
|---|---|---|---|
| GET | `/api/VeterinariansApi` | Admin, Veterinarian | Veterinerleri DTO olarak listeler (`?isActive=true` filtresi) |
| GET | `/api/VeterinariansApi/{id}` | Admin, Veterinarian | Tek veteriner (yoksa 404) |
| POST | `/api/VeterinariansApi` | Admin | Yeni veteriner (201 Created) |
| GET | `/api/availability/veterinarians?serviceId=1&date=2026-12-16` | Tüm roller | Hizmet/tarih için uygun veteriner ve saatler |
| GET | `/api/availability/times?veterinarianId=2&serviceId=1&date=2026-12-16` | Tüm roller | Bir veterinerin uygun saatleri |
| GET | `/api/pets/{id}/vaccines` | Admin, Member | Hayvanın aşı geçmişi (sahip kontrolü) |
| GET | `/api/reports/service-revenue?from=2026-11-01&to=2026-12-31` | Admin | Hizmete göre randevu sayısı ve ciro |

### 7.2 Örnek İstek ve Yanıt

**İstek:**
```http
GET /api/availability/veterinarians?serviceId=1&date=2026-12-16 HTTP/1.1
Cookie: .AspNetCore.Identity.Application=...
```

**Yanıt (200 OK):**
```json
[
  {
    "id": 2,
    "fullName": "Ayşe Yılmaz",
    "specialization": "Genel Veteriner Hekimlik",
    "phone": "05551234567",
    "email": "ayse@example.com",
    "availableTimes": ["09:00", "09:30", "10:00"]
  }
]
```

**Hatalı tarih (400 Bad Request):**
```json
{ "message": "Tarih yyyy-MM-dd biçiminde olmalıdır." }
```

**Ciro raporu (200 OK):**
```json
{
  "from": "2026-11-01",
  "to": "2026-12-31",
  "totalRevenue": 500.00,
  "totalAppointments": 1,
  "services": [
    { "serviceId": 1, "serviceName": "Genel Muayene", "appointmentCount": 1, "revenue": 500.00 }
  ]
}
```

---

## 8. MCP (Model Context Protocol) Sunucusu

MCP ucu: **`/mcp`** (HTTP transport)

### 8.1 Yetkilendirme
MCP ucu `McpAccess` politikası ile korunur. İstemci aşağıdaki başlıkları göndermelidir:

| Başlık | Değer |
|---|---|
| `X-Mcp-Api-Key` | `appsettings.Development.json` içindeki `Mcp:ApiKey` değeri |
| `X-Mcp-User-Email` | İşlemi yapacak kullanıcının e-posta adresi |

API anahtarı tanımlı değilse istek, Identity çerezine bırakılır. Araçlar yalnızca ilgili
kullanıcının verisini döndürür (ör. üye yalnızca kendi hayvanlarının aşısını sorgulayabilir).

### 8.2 Araçlar

| Araç | Açıklama | Veri Yazar mı? |
|---|---|---|
| `uygun_saatler(veterinarianId, serviceId, date)` | Veteriner + hizmet + tarih için uygun saatleri listeler. | Hayır |
| `asi_takvimi(petName)` | Hayvanın aşı geçmişini ve sonraki dozlarını döndürür. | Hayır |
| `randevu_olustur(petId, veterinarianId, serviceId, appointmentDateTime)` | "Bekliyor" durumunda randevu oluşturur; çakışma varsa nedenini açıklar. | **Evet** |
| `veteriner_listesi()` | Aktif veterinerleri uzmanlıklarıyla listeler. | Hayır |

### 8.3 Örnek MCP Çağrısı

```bash
curl -X POST https://localhost:7131/mcp \
  -H "Content-Type: application/json" \
  -H "Accept: application/json, text/event-stream" \
  -H "X-Mcp-Api-Key: <yerel-anahtar>" \
  -H "X-Mcp-User-Email: b241200016@sakarya.edu.tr" \
  -d '{
    "jsonrpc": "2.0",
    "id": 1,
    "method": "tools/call",
    "params": {
      "name": "asi_takvimi",
      "arguments": { "petName": "Pamuk" }
    }
  }'
```

**Örnek yanıt:**
```text
Pamuk adlı hayvanın aşı kayıtları:
- Aşı: Karma Aşı (Güncel), Uygulama tarihi: 04.12.2026, Sonraki doz: 04.01.2027
```

### 8.4 MCP Inspector ile Test

1. Uygulamayı çalıştırın (`dotnet run`).
2. Terminalde `npx @modelcontextprotocol/inspector` komutunu çalıştırın.
3. Transport: **HTTP / Streamable HTTP**, URL: `http://localhost:5091/mcp`.
4. **Headers** bölümüne `X-Mcp-Api-Key` ve `X-Mcp-User-Email` başlıklarını ekleyin.
5. `tools/list` ile dört aracı görün; `asi_takvimi` ve `uygun_saatler` araçlarını deneyin.

---

## 9. Proje Yapısı

```text
VeterinerKlinik/
├── Controllers/          MVC + REST API denetleyicileri
├── Data/                 ApplicationDbContext
├── DTOs/                 API veri transfer nesneleri
├── McpTools/             MCP araçları
├── Migrations/           EF Core migration'ları
├── Models/               Varlıklar ve view modelleri
├── Services/             İş kuralları (AppointmentService, ReportingService, MCP auth handler)
├── Views/                Razor sayfaları
├── wwwroot/              CSS, JS, Bootstrap, yüklenen fotoğraflar
├── Program.cs            Uygulama yapılandırması ve seed
└── appsettings.json      Bağlantı ve uygulama ayarları
```

**Ortak servis katmanı:** MVC denetleyicileri, REST API denetleyicileri ve MCP araçları
randevu oluşturma, uygunluk, çakışma ve aşı takvimi kurallarını `Services/AppointmentService.cs`
üzerinden paylaşır. Ciro/randevu raporu iş kuralı ise hem `/api/reports/service-revenue`
hem de `/Reports` MVC sayfası tarafından `Services/ReportingService.cs` üzerinden kullanılır.

---

## 10. Ekran Görüntüleri

Aşağıdaki görüntüler, uygulama çalışırken gerçek arayüzden alınmıştır
(`docs/screenshots/`). Görüntüler bir demo/veri seti üzerinden alınmıştır.

### 10.1 Giriş sayfası
![Giriş sayfası](docs/screenshots/01-login.png)

### 10.2 Admin yönetim paneli
![Admin paneli](docs/screenshots/02-admin-dashboard.png)

### 10.3 Veteriner listesi
![Veterinerler](docs/screenshots/03-veterinarians.png)

### 10.4 Hayvan listesi
![Hayvanlar](docs/screenshots/04-pets.png)

### 10.5 Randevu listesi
![Randevular](docs/screenshots/05-appointments.png)

### 10.6 Aşı kayıtları
![Aşı kayıtları](docs/screenshots/06-vaccines.png)

### 10.7 Admin rapor sayfası
![Raporlar](docs/screenshots/11-reports.png)

### 10.8 REST API yanıtı
![REST API](docs/screenshots/07-api.png)

### 10.9 MCP Inspector araç çağrısı
MCP Inspector ile `asi_takvimi` aracının gerçek çağrısı ve sonucu:

![MCP Inspector](docs/screenshots/08-mcp-inspector.png)

### 10.10 Veteriner hekim paneli
![Veteriner paneli](docs/screenshots/09-vet-dashboard.png)

### 10.11 Hayvan sahibi (üye) paneli
![Üye paneli](docs/screenshots/10-member-dashboard.png)

### 10.12 Mobil görünüm (390×844)
![Mobil admin paneli](docs/screenshots/12-mobile-admin.png)

![Mobil menü](docs/screenshots/15-mobile-menu.png)

![Mobil randevular](docs/screenshots/13-mobile-appointments.png)

![Mobil hayvanlar](docs/screenshots/14-mobile-pets.png)

---
