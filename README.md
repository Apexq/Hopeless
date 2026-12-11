# Sabah Olacak (Hopeless)

CSE 4213 Game Programming final projesi. **Track: 2D (top-down)**, Unity 6.3 LTS, URP 2D Renderer, Input System.

Saat 03:00. **Alihan** uyuyamıyor ve umutsuzluk gölgeler hâlinde odasına doluyor. Telefonuna arkadaşı Ece'den bir mesaj geliyor: "Gelsene." Oyuncu, sönük şehirde Ece'nin evine ulaşmaya çalışır. **Umut** hem canın hem de ışığındır. Umut azaldıkça dünya grileşir, müzik boğuklaşır, adımların yavaşlar ve atılışın kısalır.

## Kurulum ve Çalıştırma

1. Projeyi Unity **6000.3.x (6.3 LTS)** ile aç.
2. Üst menüden **Hopeless → Oyunu Kur (Build Everything)** seçeneğine tıkla. Bu adım katmanları, görselleri, sesleri, prefab'ları ve 3 sahneyi kodla üretir ve Build Settings'e ekler.
3. `Assets/_Project/Scenes/MainMenu.unity` açılır. **Play**'e bas.
4. Standalone build almak için: File → Build Profiles → Windows → Build.

## Kontroller

| Eylem | Klavye / Fare | Gamepad |
|---|---|---|
| Yürü | WASD / Yön tuşları | Sol çubuk |
| Atıl (dash, kısa dokunulmazlık) | Space | A (South) |
| Işık patlaması (gölgeleri iter, umut harcar) | F / Sol tık | X (West) |
| Işığını kıs, sessiz yürü (basılı tut) | Sol Shift | LT |
| Etkileşim (lamba, kapı) | E | Y (North) |
| Duraklat | Esc / P | Start |

## Oynanış

- **Umut kendiliğinden azalır** (saniyede 0,9). Oyalanmak da bir risktir.
- **Umutsuzluk dalgası** düzenli aralıklarla gelir. Önce bir boru sesi uyarır, sonra umut hızla düşer ve karanlıktaysan yakındaki gölgeler yerini sezer. Yanan bir lambanın ışığı dalgadan korur.
- **Lambalar** yakılabilir. Işığı "Fısıltı" gölgelerinin yolunu keser, yanında umut en fazla %70'e kadar dolar ve son yakılan lamba kontrol noktası olur.
- **Anılar** (fotoğraf, not, bilet) umut verir ve hikâyeyi anlatır. Kapılar belirli sayıda anı ister.
- **Mesajlar** Ece'den gelir ve büyük miktarda umut verir. **Kedinin** yanında durmak da umut verir.
- **Kırık zemin / çukur**: üstünden atılarak geçilir. Umudun azsa atılışın kısalır ve geçemezsin.
- Umudun biterse ceza yok: "Biraz dinlen." ekranı çıkar ve son lambadan devam edersin.
- **Bölüm 1, Ev (03:00)**: tüm mekanikleri sırayla öğreten ev.
- **Bölüm 2, Sokak (04:00 → şafak)**: sokak, park, alt geçit ve Ece'nin sokağı. İlerledikçe gökyüzü aydınlanır.

## Rubrik Eşleştirmesi

| Kriter | Nerede / Nasıl |
|---|---|
| **Core gameplay & mechanics** | Umut sistemi (`Scripts/Hope/HopeSystem.cs`, `HopeConfig.cs`); hareket, atılış ve input buffer (`Player/PlayerMotor.cs`); ışık patlaması (`PlayerFlare.cs`); ışığı kısma ve gizlilik (`PlayerDim.cs`, `PlayerNoiseEmitter.cs`); lamba, kontrol noktası, kapı, anı, çukur (`Scripts/World/`); umutsuzluk dalgası (`World/DespairWave.cs`) |
| **NPC / AI (25)** | Durum makinesi `AI/StateMachine.cs`; ortak temel `AI/EnemyBrain.cs` (Devriye, Şüphelen, Kaç). **Algı** `AI/Perception2D.cs`: görüş konisi, raycast ile görüş hattı, oyuncunun ışık yarıçapına bağlı görünürlük, 0..1 farkındalık, duyma (`Core/NoiseSystem.cs`), hafıza. **Yol bulma** `Pathfinding/AStarPathfinder.cs`: Tilemap ızgarasında 8 yönlü A*, binary heap, köşe kesmeme, yol yumuşatma, hedefe ulaşılamıyorsa en yakın noktaya gitme; ışıklı hücreler Fısıltılar için yasak, Ağırlık için cezalı (`PathGrid.cs`); itilebilir kutular ve kapılar dinamik engel. **Fısıltı** (`AI/Whisper/`): oyuncunun gideceği yere koşup önünü keser, görünce yakındaki düşmanları çağırır (sürü avı), yapışıp umudunu emer, ışıktan kaçar. **Ağırlık** (`AI/Weight/`): mesafe korur, ateş hattı olan nokta seçer, hedefin ilerisine nişan alıp fırlatır, canı azalınca yardım çağırır ve kaçar. Sahne görünümünde durum etiketleri ve yol gizmo'ları görülebilir. |
| **Level design** | Karakter ızgarasıyla tanımlı 2 bölüm (`Editor/Builders/LevelDefinitions.cs`): öğretici akış, cam arkasındaki gölge (görüşü öğretir), seçimli lamba yakma, umuda bağlı çukur geçişi |
| **Game feel / juice** | Ekran sarsıntısı (`CameraSystem/CameraShake.cs`), hit-stop (`Core/HitStop.cs`), parçacıklar, atılış izi, ileriye bakan kamera, vuruşta beyaz parlama, ivme eğrileri |
| **Audio** | Müzik ve 20+ efekt (kodla sentezlendi); umuda bağlı low-pass filtre ve kalp atışı (`Hope/HopeAudio.cs`); mesafe ve pan ile konumsal SFX (`Audio/AudioManager.cs`) |
| **Visuals / Polish** | URP 2D ışıklar, umuda bağlı doygunluk ve vinyet (`Hope/HopePostProcessing.cs`), şafak geçişi (`World/DawnController.cs`), animator ile karakter animasyonları |
| **UI / UX** | Ana menü, ayarlar (müzik/efekt sesi, kaydedilir), kontroller, emeği geçenler, duraklatma, dinlenme ve zafer ekranları, HUD (umut barı, anılar, saat, patlama bekleme süresi), etkileşim ipuçları, gamepad ile menü gezintisi |
| **Code quality** | Olay tabanlı sistemler, ScriptableObject ayarları, arayüzler (`IInteractable`, `IRepellable`), namespace'ler, yorumlu kod |

## Proje Yapısı

```
Assets/_Project/
  Scripts/     oyun kodu (AI, Pathfinding, Player, Hope, World, UI, Audio, Core, CameraSystem, Feedback)
  Editor/      "Hopeless" menüsü ve içerik üreticileri (görsel, ses, prefab, sahne)
  Input/       HopelessControls.inputactions
  Data/        ayar dosyaları (HopeConfig, PlayerMovementConfig, WhisperConfig, WeightConfig): Inspector'dan ayarlanabilir
  Generated/   üretilen sprite, ses, tile, materyal, animasyon
  Prefabs/, Scenes/
```

## Emeği Geçenler ve Varlıklar

- Tasarım ve programlama: [Adın Soyadın]
- Tüm görseller, sesler ve müzik proje içindeki editör kodu tarafından **prosedürel olarak üretildi** (`Editor/Builders/ArtGenerator.cs`, `SoundGenerator.cs`). Asset Store paketi veya hazır kit kullanılmadı.
- Font: Unity'nin yerleşik LegacyRuntime fontu.
- Unity paketleri: Universal RP (2D Renderer), Input System, uGUI.

> Yalnız değilsin. Zor zamanlarda bir arkadaşına, ailene ya da bir uzmana ulaşmak güçlü olmaktır.
