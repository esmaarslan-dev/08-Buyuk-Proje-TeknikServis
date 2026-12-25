# Akıllı Teknik Servis, Arıza ve Stok Yönetim Sistemi - Algoritma Akışı

## 1. Girdiler (Inputs)
* Kullanıcı / Personel Girişi: (Buraya ne girilir? Örn: Müşteri adı, telefon, cihaz markası, seri no, arıza tanımı...)

## 2. İŞLEMLER (Process - Türkçe Sözde Kod)
1. KİMLİK DOĞRULAMA:
EĞER e-posta ve şifre doğruysa -> JWT Token üret ve rolüne göre (Admin / Teknisyen / Müşteri) panele yönlendir.
DEĞİLSE -> "Hatalı e-posta veya şifre"(HTTP 401 Unauthorized) uyarısı ver.

2. ARIZA KAYDI VE STOK KONTROLÜ:
Yeni arıza kaydı açıldığında -> Durumu "Bekliyor" yap ve kayıt logu (AuditLog) oluştur.
EĞER stok adedi > 0 İSE -> stoktan 1 düş, arıza durumunu 'Onarıldı' yap.
DEĞİLSE -> 'Parça Bekliyor' uyarısı ver.

## 3. ÇIKTILAR (Outputs)
*  Müşteriye gösterien sonuç: (örn: Arıza takip numarası, güncel durum...)
* Yöneticinin gördüğü rapor: (örn: Kritik stok uyarısı, günlük kazanç, güvenlik logları)