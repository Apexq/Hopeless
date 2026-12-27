# Sabah Olacak

CSE 4213 Game Programming final projesi. **Track: 2D** (top-down), Unity 6.3 LTS.

Sabah Olacak, umutsuzluğa karşı geçen bir geceyi anlatan hikâye ve gizlilik oyunudur. 17 yaşındaki Alihan, arkadaşı Ece ile geçirdiği motor kazasından sonra üç aydır kimseyle konuşmuyor. Bu gece evden çıkıp eski okulundan, metrodan ve kazanın olduğu kavşaktan geçerek Ece'nin evine ulaşmaya çalışır. Karanlıkta gölgeler onu arar, kafasındaki bir ses de sürekli yalan söyler.

Umut hem can hem ışıktır ve kendiliğinden azalır. Azaldıkça Alihan daha az görür ve daha yavaş yürür. Anıları toplamak, lamba yakmak ve insanlarla konuşmak umut verir. Umut biterse son yakılan lambadan devam edilir. Oyun, Ece'nin kapısını çalınca kazanılır.

## Çalıştırma

Projeyi Unity 6000.3.x ile aç, `Assets/_Project/Scenes/MainMenu.unity` sahnesini açıp Play'e bas.

## Kontroller

| Eylem | Klavye / Fare | Gamepad |
|---|---|---|
| Yürü | WASD / Yön tuşları | Sol çubuk |
| Atıl | Space | A |
| Fener darbesi (saldırı) | Sol tık / J | X |
| Selektör (ışık patlaması, umut harcar) | F / Sağ tık | RB |
| Işığını kıs, sessiz yürü | Sol Shift (basılı) | LT |
| Etkileşim | E | Y |
| Duraklat | Esc / P | Start |
| AI görünümü | F1 | Select |

## Özellikler ve rubrik kriterleri

| Kriter | Oyundaki karşılığı |
|---|---|
| NPC and enemy AI | 3 düşman türü (Fısıltı, Ağırlık, Yalan) ve 7 dost NPC; durum makinesi, menzil + raycast ile görüş, ızgarada A*, ayarlar ScriptableObject'te |
| Player control and game feel | Input System, ivme eğrisi, tuş hafızası, ekran sarsıntısı, hit-stop; kontroller oyunda anlatılır |
| Core loop and game state | Kazanma ve kaybetme, ana menü, duraklatma, yeniden başlatma; geçişleri `GameStateManager` yönetir |
| Level design | Tilemap ile 4 bölüm (Ev, Okul, Metro, Sokak), artan zorluk, ışıkla yönlendirme |
| 2D physics and interaction | Rigidbody2D, trigger'lar ve katmanlar; lamba, kapı, anı, çukur, itilebilir kutu |
| UI and HUD | Olaylarla güncellenen HUD; klavye ve gamepad ile gezilen menüler |
| Visuals and animation | Geçişli Animator, vuruş ve toplama parçacıkları, 2D ışıklar |
| Audio | Müzik, efektler, fısıltılar; menüde ses ayarı |
| Code architecture | Tek işli bileşenler, ScriptableObject verisi, olaylar ve arayüzler |
| Build, stability and performance | Windows build'i |

Oyun kodu `Assets/_Project/Scripts`, ayar dosyaları `Assets/_Project/Data` klasöründedir.

## Emeği geçenler ve varlıklar

- Tasarım ve programlama: Beşir Seçilmiş
- Görseller, sesler ve müzik proje içindeki editör koduyla üretildi; Asset Store paketi kullanılmadı.
- Font: Unity'nin yerleşik LegacyRuntime fontu. Unity paketleri: Universal RP, Input System, uGUI.
