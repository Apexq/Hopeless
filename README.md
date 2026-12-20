# Sabah Olacak (Hopeless)

CSE 4213 Game Programming final projesi. **Track: 2D (top-down)**, Unity 6.3 LTS, URP 2D Renderer, Input System.

Saat 03:00. **Alihan** 17 yaşında. Geçen yaz kendi parasıyla aldığı ve parça parça topladığı eski motoru **Kuzgun** onun özgürlüğüydü. Bahar sonunda yağmurlu bir gece, arkasında arkadaşı Ece varken, alt geçidin ağzındaki kavşakta fren tutmadı: Alihan'ın bacağı, Ece'nin bileği kırıldı, Kuzgun bir daha çalışmadı. O gece acilde nöbetçi hemşire olan annesi elini tutup "Korkma oğlum. Sabah olacak." dedi. Sonra sınavda kaldı, Ece'nin yüzüne bakamadı ve üç aydır kimsenin telefonuna çıkmıyor. Bu gece karanlıkta biri fısıldıyor ve sesi kendi sesine çok benziyor. Ece üç aydır yazıyor: "Kızgın değilim. Gelsene." Oyuncu, evden çıkıp eski okulun, metronun ve kazanın olduğu kavşağın içinden Ece'nin evine ulaşmaya çalışır. **Umut** hem canın hem de ışığındır. Umut azaldıkça gördüğün çember daralır, dünya grileşir, müzik boğuklaşır, fısıltılar yükselir, adımların yavaşlar ve bacağın sızladığı için atılışın kısalır.

## Kurulum ve Çalıştırma

1. Projeyi Unity **6000.3.x (6.3 LTS)** ile aç.
2. Üst menüden **Hopeless → Oyunu Kur (Build Everything)** seçeneğine tıkla. Bu adım katmanları, görselleri, sesleri, prefab'ları ve 5 sahneyi (ana menü + 4 bölüm) kodla üretir ve Build Settings'e ekler.
3. `Assets/_Project/Scenes/MainMenu.unity` açılır. **Play**'e bas.
4. Standalone build almak için: File → Build Profiles → Windows → Build.

## Kontroller

| Eylem | Klavye / Fare | Gamepad |
|---|---|---|
| Yürü | WASD / Yön tuşları | Sol çubuk |
| Atıl (dash, kısa dokunulmazlık) | Space | A (South) |
| Selektör: ışık patlaması (gölgeleri iter, umut harcar) | F / Sol tık | X (West) |
| Işığını kıs, sessiz yürü (basılı tut) | Sol Shift | LT |
| Etkileşim (lamba, kapı) | E | Y (North) |
| Duraklat | Esc / P | Start |
| AI görünümü (düşmanların ne düşündüğü) | F1 | Select |

## Oynanış

- **Açılış kabusu (kaza gecesi)**: oyun oynanabilir bir kabusla başlar. Yağmurlu bir gece sokağında (iki şeritli yol, kesik orta çizgi, kaldırımlar, sokak lambaları, ışığı yanan ve kepenkleri inmiş dükkânlar, yaya geçitli bir kavşak) Kuzgun motoru çalışır hâlde bekler. Alihan irkilip zıplar ("!") ve kafasının üstündeki konuşma balonunda "Kuzgun?! Sen... çalışıyor musun?" der. Sonra arkada oturan Ece'yi görür; Ece kendi balonunda "Hadi Alihan! Daha hızlı!" diye güler. Alihan'ın ve Ece'nin gerçek sözleri balonla, kafasındaki sesler mor fısıltı yazılarıyla gösterilir. Rüyadaki gibi bacakları ağırdır. Yaklaştıkça motor kayarak uzaklaşır. Tam yetiştiğinde Ece "Alihan... yavaşla." der ve motor son gazla fırlar. Kavşaktan bir araba çıkar: korna, kilitlenen frenler, çarpışma. Motor yan yatıp kıvılcımlar saçarak asfaltta kayar, Ece yola savrulur; geriye yalnızca yağmur ve stop eden motor kalır. Ece kalkmaz... sonra gölge olarak kalkar ("Senin yüzünden."). Ardından suçluluk gelir: sesler her yönden, giderek daha sık ve daha yüksek konuşur ("Ece öldü.", "Senin yüzünden öldü.", "Yavaşlamadın.", "Frene basmadın.", "Onu sen bindirdin.", "Katil."). Alihan "Hayır... Hayır, ben..." diye kekeler ve sonunda bütün sesler üst üste biner. (Bu ses yalan söylüyor: oyunun sonunda Ece'nin yaşadığı ortaya çıkar.) Görüş çemberi kapanır, kalp atışı yükselir, parlayan gözler yaklaşır ve devrik motorun farı her yeri beyaza boğar. Alihan yatağında uyanır, nefes nefese ayağa fırlar. Sesler sırayla çalar (müzik seslere yer açar, kazadan önce susar) ve her sesli cümlenin altyazısı vardır. Bölümü yeniden başlatınca kabus atlanır.
- **Kaza kavşağı**: son bölümde alt geçitteki kavşakta fren izleri ve taze çiçekler durur. Alihan ilk kez durup bakar: "Burada oldu. Biri buraya taze çiçek bırakmış." Yalancı ses hemen ekler: "Çiçekler kimin için sanıyorsun?"
- **Yalan söyleyen ses**: fısıltılar bölüm bölüm Ece hakkında daha büyük yalanlar söyler: "Acıdığı için yazıyor", "Mesajları eski", "O numara artık kullanılmıyor", "Ece o gece kalkmadı", "Orada kimse yok". Ece'nin her mesajından sonra ses araya girip cevap verir (`Pickup.cs` → `DespairWhispers.SayLater`). Oyuncu bir an Ece'nin öldüğünden şüphelenir. Finalde kapı açılır ve her yalan tek tek çürür: telefon şarjdaymış, çiçekleri Ece her ay bırakıyormuş. Oyunun sürprizi "Ece ölmüş" değil, "umutsuzluk sana yalan söylüyormuş" olur.
- **Umut kendiliğinden azalır** (saniyede 0,9). Oyalanmak da bir risktir.
- **Görüş çemberi**: Alihan yalnızca çevresindeki bir daireyi görür, dışı neredeyse siyahtır. Umut azaldıkça daire daralır (umut %100'de 15 birim, %0'da 1,7 birim). Selektör daireyi bir anlığına açar, lamba ışığında daire hiç küçülmez.
- **Fısıltılar**: umut %65'in altına inince Alihan'ın kafasındaki sesler konuşmaya başlar. Umut azaldıkça sıklaşır ve yükselirler. Sözler ekranda da belirir, yani ses kapalıyken de anlaşılır.
- **Umutsuzluk dalgası** düzenli aralıklarla gelir. Önce bir boru sesi uyarır, sonra umut hızla düşer ve karanlıktaysan yakındaki gölgeler yerini sezer. Yanan bir lambanın ışığı dalgadan korur.
- **Lambalar** yakılabilir. Işığı "Fısıltı" gölgelerinin yolunu keser, yanında umut en fazla %70'e kadar dolar ve son yakılan lamba kontrol noktası olur.
- **Anılar** (fotoğraf, not, bilet) umut verir ve hikâyeyi anlatır. Kapılar belirli sayıda anı ister.
- **Mesajlar** Ece'den gelir ve büyük miktarda umut verir. **Kedinin** yanında durmak da umut verir.
- **Kırık zemin / çukur**: üstünden atılarak geçilir. Umudun azsa atılışın kısalır ve geçemezsin.
- Umudun biterse ceza yok: "Biraz dinlen." ekranı çıkar ve son lambadan devam edersin.
- **Bölüm 1, Ev (03:00)**: tüm mekanikleri sırayla öğreten ev.
- **Bölüm 2, Okul (03:40)**: uzun koridor, sınıflar, kütüphane ve spor salonu. Çökmüş zemini atılarak geç ya da spor salonundan dolaş.
- **Bölüm 3, Metro (04:15)**: iki peron arasında raylar. Peronlar yer yer çökmüş, taraf değiştirmek gerekir.
- **Bölüm 4, Sokak (04:50 → şafak)**: sokak, park, alt geçit ve Ece'nin sokağı. İlerledikçe gökyüzü aydınlanır.
- Her bölüm hikâye sayfalarıyla açılır, oyun bir final sahnesiyle biter. Ana menüdeki **Devam et** son ulaşılan bölümden başlatır.

## Rubrik Eşleştirmesi

| Kriter | Nerede / Nasıl |
|---|---|
| **Core gameplay & mechanics** | Umut sistemi (`Scripts/Hope/HopeSystem.cs`, `HopeConfig.cs`); hareket, atılış ve input buffer (`Player/PlayerMotor.cs`); selektör / ışık patlaması (`PlayerFlare.cs`); ışığı kısma ve gizlilik (`PlayerDim.cs`, `PlayerNoiseEmitter.cs`); lamba, kontrol noktası, kapı, anı, çukur (`Scripts/World/`); umutsuzluk dalgası (`World/DespairWave.cs`); umuda bağlı görüş çemberi (`Hope/DespairVision.cs`) |
| **NPC / AI (25)** | Durum makinesi `AI/StateMachine.cs`; ortak temel `AI/EnemyBrain.cs` (Devriye, Şüphelen, Kaç). **Algı** `AI/Perception2D.cs`: görüş konisi, raycast ile görüş hattı, oyuncunun ışık yarıçapına bağlı görünürlük, 0..1 farkındalık, duyma (`Core/NoiseSystem.cs`), hafıza. **Yol bulma** `Pathfinding/AStarPathfinder.cs`: Tilemap ızgarasında 8 yönlü A*, binary heap, köşe kesmeme, yol yumuşatma, hedefe ulaşılamıyorsa en yakın noktaya gitme; ışıklı hücreler Fısıltılar için yasak, Ağırlık için cezalı (`PathGrid.cs`); itilebilir kutular ve kapılar dinamik engel. **Fısıltı** (`AI/Whisper/`): oyuncunun gideceği yere koşup önünü keser, görünce yakındaki düşmanları çağırır (sürü avı), yapışıp umudunu emer, ışıktan kaçar. **Ağırlık** (`AI/Weight/`): mesafe korur, ateş hattı olan nokta seçer, hedefin ilerisine nişan alıp fırlatır, canı azalınca yardım çağırır ve kaçar. **Oyun içi AI görünümü (F1)** (`AI/AIDebugView.cs`): her düşmanın görüş konisi (oyuncunun ışığıyla uzayan gerçek menzili), görüş ışını (duvar keserse gri), kalan A* yolu, devriye rotası, son gördüğü yer, ses halkaları, durum adı ve farkındalık barı; renk duruma göre değişir. |
| **Level design** | Bölüm 1'in açılışı: dükkânlı bir gece sokağı (yol, kaldırım ve yaya geçidi harf karakterleriyle çiziliyor; sokağa bakan duvarlar kendiliğinden vitrin, kapı, kepenk, tabela ve çatıya dönüşüyor: `SceneFactory.WallTile`) ve onu yöneten `World/NightmarePrologue.cs` (koşulan ama ulaşılamayan motor, konuşma balonları `UI/SpeechBubble.cs`, yağmur, kavşakta çarpışma, kıvılcımla kayan motor ve savrulan Ece, kazaya kayan kamera ve görüş çemberi, umudu düşürerek var olan sistemlerle karanlık/fısıltı/kalp atışı, beyaz flaşla yatakta uyanma); son bölümde kaza kavşağı (`World/StoryTrigger.cs`); Karakter ızgarasıyla tanımlı 4 bölüm (`Editor/Builders/LevelDefinitions.cs`): öğretici akış, cam arkasındaki gölge (görüşü öğretir), seçimli lamba yakma, umuda bağlı çukur geçişi, kısa-riskli / uzun-güvenli yol seçimi (okul), taraf değiştirme (metro) |
| **Game feel / juice** | Ekran sarsıntısı (`CameraSystem/CameraShake.cs`), hit-stop (`Core/HitStop.cs`), parçacıklar, atılış izi, ileriye bakan kamera, vuruşta beyaz parlama, ivme eğrileri |
| **Audio** | Müzik ve 25+ efekt (kodla sentezlendi); kabus müziği (alçak bir uğultu), yağmur, rölantideki ve gaz açan motor, korna, ıslak asfaltta fren, çarpışma (gümleme, ezilen metal, metal çınlaması, dağılan cam), asfaltta sürtünen metal, yere düşüş, stop eden motor, kabusun sonundaki suçluluk korosu (sentezlenmiş 8 cümle, sağdan soldan, giderek sıklaşan), yükselen gerilim sesi ve uyanınca nefes nefese kalma (rezonatörlerden geçen gürültüyle soluma); Türkçe cümleleri fısıldayan formant sentezleyici (`Editor/Builders/WhisperSynth.cs`) ve umuda bağlı fısıltılar (`Hope/DespairWhispers.cs`); umuda bağlı low-pass filtre ve kalp atışı (`Hope/HopeAudio.cs`); mesafe ve pan ile konumsal SFX (`Audio/AudioManager.cs`) |
| **Visuals / Polish** | URP 2D ışıklar, görüş çemberi için özel shader (`Shaders/DespairVision.shader`), umuda bağlı doygunluk ve vinyet (`Hope/HopePostProcessing.cs`), şafak geçişi (`World/DawnController.cs`), animator ile karakter animasyonları |
| **UI / UX** | Ana menü, kayıtlı bölümden devam (`Core/GameProgress.cs`), daktilo efektli hikâye sayfaları (`UI/StoryCardUI.cs`), ekranda fısıltı yazıları (`UI/WhisperTextUI.cs`), ayarlar (müzik/efekt sesi, kaydedilir), kontroller, emeği geçenler, duraklatma, dinlenme ve zafer ekranları, HUD (umut barı, anılar, saat, patlama bekleme süresi), etkileşim ipuçları, gamepad ile menü gezintisi |
| **Code quality** | Olay tabanlı sistemler, ScriptableObject ayarları, arayüzler (`IInteractable`, `IRepellable`), namespace'ler, yorumlu kod |

## Proje Yapısı

```
Assets/_Project/
  Scripts/     oyun kodu (AI, Pathfinding, Player, Hope, World, UI, Audio, Core, CameraSystem, Feedback)
  Editor/      "Hopeless" menüsü ve içerik üreticileri (görsel, ses, prefab, sahne)
  Shaders/     görüş çemberi shader'ı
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
