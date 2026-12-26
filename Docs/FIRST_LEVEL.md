# İlk Bölüm: Gizemli Sahil

## Oyuncu hedefi
Oyuncu sahilde uyanır. Ekrandaki kısa yönlendirmeyi takip ederek palmiye ağaçlarının arasındaki patikaya yürür, parlayan ipucunu bulur ve hazine sandığına ulaşır.

## Bölüm akışı
1. **Uyanış:** Kamera karakteri ve sahili gösterir. Görev: "Etrafı keşfet."
2. **Keşif:** Oyuncu joystick ile yürür. Sahil yolunun başındaki işaretli alana yaklaşır.
3. **İpucu:** Bir etkileşim alanına girince "İlk ipucunu buldun!" mesajı gösterilir.
4. **Hazine:** Sandık alanına girince bölüm tamamlanır ve ilerleme yerel olarak kaydedilir.

## Unity sahne kurulumu
1. Unity Hub'da Unity 6 ile **Universal 3D (URP)** proje şablonunu seç. URP şablonu render pipeline ayarlarını otomatik kurar.
2. Depodaki `Assets` klasörünü Unity projesine kopyala.
3. Unity derlemeyi bitirdikten sonra üst menüden **Kayip Ada > Build Gizemli Sahil Scene** komutunu çalıştır.
4. Oluşturulan `Assets/Scenes/GizemliSahil.unity` sahnesini aç ve Play'e bas.
5. Mobil dokunmatik arayüz testi için Game penceresini telefon çözünürlüğüne yakın dikey bir en-boy oranına ayarla.
6. Ayrıntılı giriş sistemi ve cihaz derleme notları için `Docs/BUILD_AND_TEST.md` dosyasını izle.

## Mobil arayüz
- Sol alt: hareket joystick'i.
- Üst bölüm: kısa görev metni.
- Sağ taraf: isteğe bağlı etkileşim düğmesi (sonraki geliştirme).
- Büyük, okunaklı Türkçe metinler ve sade simgeler kullan.

## Çocuklara uygunluk
Şiddet, korkutucu içerik, sohbet veya reklam zorunluluğu yoktur. Oyun çevrimdışı oynanacak şekilde tasarlanır.
