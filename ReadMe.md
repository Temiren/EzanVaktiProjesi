# ☪️ İTTİHAT VAKTİ (ASP.NET Core MVC)

> *"Muzafferiyet; süngüde ve secdededir."*

Bu proje, standart bir Ezan Vakti uygulamasını; **İttihat ve Terakki** döneminin estetiği, tarihi dokusu ve ruhu ile harmanlayarak **ASP.NET Core MVC** mimarisiyle geliştirilmiş halidir.



## 🎯 Proje Özellikleri

* **Dinamik Arka Plan:** CSS Keyframes kullanılarak oluşturulmuş, birbirini "Billboard" mantığıyla iten kayar resim animasyonları (Enver, Talat ve Cemal Paşa görselleri).
* **Akıllı Şehir Eşleşmesi (Dictionary):** Arka planda API servisine İngilizce parametre (Örn: `Elazig`) gönderilirken, arayüzde tarihi Osmanlı sancak isimleri (Örn: `Mamuretülaziz`) gösterilir.
* **SelectListItem Yapısı:** Controller tarafında hazırlanan veri paketleri `asp-items` tag helper'ı ile View tarafına hatasız aktarılır.
* **API Entegrasyonu:** `Aladhan API` kullanılarak anlık namaz vakitleri, Hicri ve Miladi takvim verileri JSON formatında çekilip işlenir.
* **Tasarım:** Bootstrap Grid sistemi üzerine kurulu, özel "Resmi Evrak" temalı CSS giydirmesi.

## 🛠️ Kullanılan Teknolojiler

* C# & .NET 6.0 / 7.0
* ASP.NET Core MVC
* HTML5 & CSS3
* Bootstrap 5
* RESTful API Consumption (HttpClient)

## 🚀 Kurulum

Projeyi yerel makinenizde çalıştırmak için:

1.  Projeyi klonlayın:
    ```bash
    git clone [https://github.com/KULLANICIADIN/IttihatVakti.git](https://github.com/KULLANICIADIN/IttihatVakti.git)
    ```
2.  Proje dizinine gidin ve çalıştırın:
    ```bash
    dotnet run
    ```

---
*Bu proje Bilgisayar Programcılığı 2. Sınıf ödevi kapsamında geliştirilmiştir.*