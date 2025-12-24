using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Linq;

namespace EzanVaktiProjesi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(string sehir)
        {
            if (string.IsNullOrEmpty(sehir))
            {
                sehir = "Istanbul";
            }

            // --- GÜNCELLENMİŞ ŞEHİR SÖZLÜĞÜ ---
            // Sol Taraf (Key): API'ye giden İngilizce kod.
            // Sağ Taraf (Value): Ekranda görünen isim (Hem Modern / Hem Eski)

            Dictionary<string, string> sehirSozlugu = new Dictionary<string, string>()
            {
                {"Adana", "Adana"},
                {"Adiyaman", "Adıyaman / Hısn-ı Mansur"},
                {"Afyon", "Afyon / Karahisar-ı Sahib"},
                {"Agri", "Ağrı / Karaköse"},
                {"Aksaray", "Aksaray"},
                {"Amasya", "Amasya"},
                {"Ankara", "Ankara / Angora"},
                {"Antalya", "Antalya / Teke Sancağı"},
                {"Ardahan", "Ardahan"},
                {"Artvin", "Artvin / Livane"},
                {"Aydin", "Aydın"},
                {"Balikesir", "Balıkesir / Karesi"},
                {"Bartin", "Bartın"},
                {"Batman", "Batman"},
                {"Bayburt", "Bayburt"},
                {"Bilecik", "Bilecik / Ertuğrul"},
                {"Bingol", "Bingöl / Çapakçur"},
                {"Bitlis", "Bitlis"},
                {"Bolu", "Bolu"},
                {"Burdur", "Burdur"},
                {"Bursa", "Bursa / Hüdavendigar"},
                {"Canakkale", "Çanakkale / Kale-i Sultaniye"},
                {"Cankiri", "Çankırı / Kengiri"},
                {"Corum", "Çorum"},
                {"Denizli", "Denizli"},
                {"Diyarbakir", "Diyarbakır / Diyar-ı Bekr"},
                {"Duzce", "Düzce"},
                {"Edirne", "Edirne (Paşa Sancağı)"},
                {"Elazig", "Elazığ / Mamuretülaziz"},
                {"Erzincan", "Erzincan"},
                {"Erzurum", "Erzurum"},
                {"Eskisehir", "Eskişehir"},
                {"Gaziantep", "Gaziantep / Ayıntab"},
                {"Giresun", "Giresun"},
                {"Gumushane", "Gümüşhane"},
                {"Hakkari", "Hakkari / Çölemerik"},
                {"Hatay", "Hatay / İskenderun Sancağı"},
                {"Igdir", "Iğdır"},
                {"Isparta", "Isparta / Hamidabad"},
                {"Istanbul", "İstanbul / Dersaadet (Payitaht)"},
                {"Izmir", "İzmir"},
                {"Kahramanmaras", "Kahramanmaraş / Maraş"},
                {"Karabuk", "Karabük"},
                {"Karaman", "Karaman"},
                {"Kars", "Kars"},
                {"Kastamonu", "Kastamonu"},
                {"Kayseri", "Kayseri"},
                {"Kilis", "Kilis"},
                {"Kirikkale", "Kırıkkale"},
                {"Kirklareli", "Kırklareli / Kırkkilise"},
                {"Kirsehir", "Kırşehir"},
                {"Kocaeli", "Kocaeli / İzmit Sancağı"},
                {"Konya", "Konya"},
                {"Kutahya", "Kütahya"},
                {"Malatya", "Malatya"},
                {"Manisa", "Manisa / Saruhan"},
                {"Mardin", "Mardin"},
                {"Mersin", "Mersin"},
                {"Mugla", "Muğla / Menteşe"},
                {"Mus", "Muş"},
                {"Nevsehir", "Nevşehir / Muşkara"},
                {"Nigde", "Niğde"},
                {"Ordu", "Ordu"},
                {"Osmaniye", "Osmaniye / Cebelibereket"},
                {"Rize", "Rize / Lazistan Sancağı"},
                {"Sakarya", "Sakarya / Adapazarı"},
                {"Samsun", "Samsun / Canik"},
                {"Sanliurfa", "Şanlıurfa / Urfa"},
                {"Siirt", "Siirt"},
                {"Sinop", "Sinop"},
                {"Sirnak", "Şırnak"},
                {"Sivas", "Sivas"},
                {"Tekirdag", "Tekirdağ / Tekfurdağı"},
                {"Tokat", "Tokat"},
                {"Trabzon", "Trabzon"},
                {"Tunceli", "Tunceli / Dersim"},
                {"Usak", "Uşak"},
                {"Van", "Van"},
                {"Yalova", "Yalova"},
                {"Yozgat", "Yozgat / Bozok"},
                {"Zonguldak", "Zonguldak"}
            };

            // --- HAZIR PAKETLEME (VIEW İÇİN) ---
            List<SelectListItem> sehirListesi = new List<SelectListItem>();

            foreach (var item in sehirSozlugu)
            {
                sehirListesi.Add(new SelectListItem
                {
                    Value = item.Key,   // Arka plan kodu (Elazig)
                    Text = item.Value,  // Görünen yazı (Elazığ / Mamuretülaziz)
                    Selected = (item.Key == sehir)
                });
            }

            ViewBag.HazirSehirListesi = sehirListesi;

            // Başlık Seçimi
            if (sehirSozlugu.ContainsKey(sehir))
            {
                ViewBag.BaslikSehir = sehirSozlugu[sehir];
            }
            else
            {
                ViewBag.BaslikSehir = sehir;
            }

            // --- API İŞLEMLERİ ---
            string ulke = "Turkey";
            string adres = $"http://api.aladhan.com/v1/timingsByCity?city={sehir}&country={ulke}&method=13";

            using (var client = new HttpClient())
            {
                var cevap = client.GetStringAsync(adres).GetAwaiter().GetResult();
                var veri = JsonNode.Parse(cevap);

                ViewBag.MiladiTarih = veri["data"]["date"]["readable"].ToString();

                string hGun = veri["data"]["date"]["hijri"]["day"].ToString();
                string hYil = veri["data"]["date"]["hijri"]["year"].ToString();
                int hAyNo = (int)veri["data"]["date"]["hijri"]["month"]["number"];

                string[] osmanliAylar = {
                    "", "Muharrem", "Safer", "Rebiülevvel", "Rebiülahir",
                    "Cemaziyelevvel", "Cemaziyelahir", "Receb", "Şaban",
                    "Ramazan", "Şevval", "Zilkade", "Zilhicce"
                };
                ViewBag.HicriTarih = $"{hGun} {osmanliAylar[hAyNo]} {hYil}";

                ViewBag.Imsak = veri["data"]["timings"]["Fajr"].ToString();
                ViewBag.Gunes = veri["data"]["timings"]["Sunrise"].ToString();
                ViewBag.Ogle = veri["data"]["timings"]["Dhuhr"].ToString();
                ViewBag.Ikindi = veri["data"]["timings"]["Asr"].ToString();
                ViewBag.Aksam = veri["data"]["timings"]["Maghrib"].ToString();
                ViewBag.Yatsi = veri["data"]["timings"]["Isha"].ToString();
            }

            return View();
        }

        public IActionResult Nasihat()
        {
            return View();
        }
    }
}