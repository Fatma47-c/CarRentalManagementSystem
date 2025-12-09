# 🚗 Car Rental Management System

Kapsamlı bir araç kiralama yönetim sistemi. Araç ekleme, tarih aralığına göre müsaitlik kontrolü, rezervasyon oluşturma, çakışma engelleme, iptal etme, gelir hesaplama, raporlama ve JSON veri kaydı/yükleme gibi özellikler içerir.

---

## 📌 Özellikler

### 🔹 Araç Yönetimi
- Araç ekleme (plaka, marka/model, günlük & saatlik fiyat, kategori)
- Tüm araçları kategoriye göre **renkli** listeleme
- Varsayılan araç havuzunun otomatik yüklenmesi
- Kategori renklendirme:
  - **Economy → Yeşil**
  - **Standard → Gri**
  - **Premium → Cyan**
  - **Luxury → Sarı**
  - **SUV → Magenta**

### 🔹 Rezervasyon Sistemi
- Tarih aralığı çakışmasını engelleyen kontrol
- Günlük veya saatlik kiralama seçeneği
- Dinamik fiyat hesaplama (kategori çarpanı + gün/saat)
- Math.Ceiling ile tam gün/saat birimine yuvarlama
- Rezervasyonların ID ile otomatik numaralandırılması
- Rezervasyon iptali (plaka veya ID bazlı)
- Tüm rezervasyonların renkli ve okunabilir formatta listelenmesi

### 🔹 Sorgulama Fonksiyonları
- Müşteri adına göre rezervasyon arama  
- Plakaya göre arama  
- Tarih aralığına göre aktif rezervasyonları bulma  
- En çok kiralanan aracı hesaplama  
- Bir müşterinin tüm rezervasyon geçmişini görüntüleme  

---

## 💾 Veri Saklama (JSON)

Tüm araçlar ve rezervasyonlar JSON formatında kaydedilebilir ve tekrar yüklenebilir.

Kullanılan fonksiyonlar:
- `SaveDataToJson(path)`
- `LoadDataFromJson(path)`

Bu sayede uygulama kapatılsa bile bilgiler kalıcıdır.

---

## 📊 Raporlama

TXT formatında dışa aktarma özellikleri:
- **Toplam gelir raporu**
- **Müşteri rezervasyon raporu**
- **En çok kiralanan araç raporu**

**Örnek çıktı:**
Toplam gelir: 15600 TL
Tarih: 09.12.2025 22:18
---

## 🧮 Fiyat Hesaplama Mantığı

Kategori çarpan örnekleri:

| Kategori  | Çarpan |
|----------|--------|
| Economy  | 0.95   |
| SUV      | 1.07   |
| Premium  | 1.10   |
| Luxury   | 1.00   |
| Standard | 1.00   |

---

## 📋 Kullanım Akışı (Konsol Menü)

Program açıldığında kullanıcıya 14 seçenek sunulur:

1. Araç ekle  
2. Araçları listele  
3. Müsait araçları listele  
4. Rezervasyon ekle  
5. Rezervasyon iptal et (plaka)  
6. Rezervasyon iptal et (ID)  
7. Toplam geliri göster  
8. Müşteri rezervasyonlarını göster  
9. En çok kiralanan aracı göster  
10. Tüm rezervasyonları listele  
11. Rezervasyon arama  
12. Verileri JSON'a kaydet  
13. JSON'dan yükle  
14. Raporları dışa aktar  

---

## 🖼 Örnek Konsol Çıktısı

PLAKA | MODEL | GÜNLÜK | SAATLİK | KATEGORİ

34EKN312 | Renault Clio | 900.00 | 80.00 | Economy
16RST189 | Fiat Egea | 1000.00 | 90.00 | Standard
07MTR664 | Audi A3 | 1800.00 | 140.00 | Premium
34LAM650 | Lamborghini Huracán EVO | 18500.00 | 1150.00 | Luxury
---

## 🛠 Kullanılan Teknolojiler

- **C#**
- **.NET Console App**
- **System.Text.Json**
- **LINQ**
- **File IO**
- **Console Color API**

---

## 🎯 Projenin Amacı

Bu projenin temel amacı, gerçek bir araç kiralama şirketinin operasyonlarını yazılım bakış açısıyla modelleyerek **tam işlevsel bir rezervasyon yönetim sistemi geliştirmektir**.

Proje ile hedeflenen yetkinlikler:

- Nesne yönelimli programlama (OOP) prensiplerinin sınıflar, özellikler ve metotlar üzerinden uygulanması  
- Tarih çakışma kontrolü, müsaitlik algoritmaları ve fiyat hesaplama gibi iş kurallarının gerçekçi şekilde modellenmesi  
- JSON tabanlı veri saklama ile bilgilerin kalıcı olarak yönetilmesi  
- LINQ kullanarak veri sorgulama ve filtreleme yeteneğinin geliştirilmesi  
- Konsol tabanlı uygulamalarda kullanıcı deneyimi, renkli çıktı ve okunabilir menü tasarımı  
- Rapor üretme ve dosya işlemleri gibi kurumsal uygulamalarda sıkça karşılaşılan fonksiyonların uygulanması  

Bu proje, hem akademik hem de profesyonel seviyede değerlendirilebilecek; mimarisi ve iş mantığı oturmuş bir araç kiralama yönetim sistemi sunar.

---

## 👩‍💻 Geliştirici

**Fatmagül ÇELİK — Computer Engineering Student**  
Siber güvenlik ve yazılım geliştirme alanında kendini geliştiren bir mühendis adayı.

---