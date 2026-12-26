# İlk Bölüm: Gizemli Sahil

## Oyuncu hedefi
Oyuncu sahilde uyanır. Ekrandaki kısa yönlendirmeyi takip ederek palmiye ağaçlarının arasındaki patikaya yürür, parlayan ipucunu bulur ve hazine sandığına ulaşır.

## Bölüm akışı
1. **Uyanış:** Kamera karakteri ve sahili gösterir. Görev: "Etrafı keşfet."
2. **Keşif:** Oyuncu joystick ile yürür. Sahil yolunun başındaki işaretli alana yaklaşır.
3. **İpucu:** Bir etkileşim alanına girince "İlk ipucunu buldun!" mesajı gösterilir.
4. **Hazine:** Sandık alanına girince bölüm tamamlanır ve ilerleme yerel olarak kaydedilir.

## Unity sahne kurulumu
1. Unity 6'da 3D URP projesi oluştur.
2. Sahneye zemin, deniz, kum, palmiye ve kaya modelleri yerleştir.
3. Player adında boş nesne oluştur; CharacterController ve PlayerMovement ekle.
4. Main Camera'ya ThirdPersonCamera ekle; target alanına Player nesnesini ata.
5. Canvas içine joystick arka planı ve kolu oluştur; VirtualJoystick bileşenini arka plan nesnesine ekle. Joystick alanını PlayerMovement.joystick alanına bağla.
6. Patika ipucu ve sandık için Collider ekle, Is Trigger seçeneğini aç; ilgili nesnelere QuestTrigger ekle. İlkine `Clue`, sandığa `Treasure` yaz.
7. Sahneye QuestManager ekle ve HUD metin alanını bağla.

## Mobil arayüz
- Sol alt: hareket joystick'i.
- Üst bölüm: kısa görev metni.
- Sağ taraf: isteğe bağlı etkileşim düğmesi (sonraki geliştirme).
- Büyük, okunaklı Türkçe metinler ve sade simgeler kullan.

## Çocuklara uygunluk
Şiddet, korkutucu içerik, sohbet veya reklam zorunluluğu yoktur. Oyun çevrimdışı oynanacak şekilde tasarlanır.
