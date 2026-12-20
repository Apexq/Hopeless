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
| Atıl (dash, kısa dokunulmazlık, 1,5 sn bekleme; ekranın sol altındaki daire dolunca hazır) | Space | A (South) |
| Selektör: ışık patlaması (gölgeleri iter, umut harcar) | F / Sol tık | X (West) |
| Işığını kıs, sessiz yürü (basılı tut) | Sol Shift | LT |
| Etkileşim (lamba, kapı) | E | Y (North) |
| Duraklat | Esc / P | Start |
| AI görünümü (düşmanların ne düşündüğü) | F1 | Select |

## Oynanış

- **Açılış kabusu (kaza gecesi)**: oyun oynanabilir bir kabusla başlar. Yağmurlu bir gece sokağında (iki şeritli yol, kesik orta çizgi, kaldırımlar, sokak lambaları, ışığı yanan ve kepenkleri inmiş dükkânlar, yaya geçitli bir kavşak) Kuzgun motoru çalışır hâlde bekler ve üstünde... o geceki Alihan'ın kendisi oturur, arkasında da Ece. Alihan irkilip zıplar ("!") ve kafasının üstündeki konuşma balonunda "Kuzgun?! O... ben miyim?" der: o geceyi dışarıdan, bir daha izlemektedir. Ece kendi balonunda motoru süren Alihan'a "Hadi Alihan! Daha hızlı!" diye güler. Kazadan önce hiç ses yoktur: Alihan'ın ve Ece'nin sözleri yalnızca balonla görünür (Ece'yi sentez bir sesle seslendirmek yerine), kafasındaki sesler ancak kazadan sonra "Senin yüzünden." ile başlar. Rüyadaki gibi bacakları ağırdır; kabusta atılamaz ve Selektör yakamaz. Yaklaştıkça motor kayarak uzaklaşır. Tam yetiştiğinde Ece "Alihan... yavaşla." der ve motor son gazla fırlar. Kavşaktan bir araba çıkar: korna, kilitlenen frenler, çarpışma. Motor yan yatıp kıvılcımlar saçarak asfaltta kayar, iki Alihan'ın gözü önünde o geceki Alihan ve Ece yola savrulur; geriye yalnızca yağmur ve stop eden motor kalır. O geceki Alihan solup kaybolur, Ece kalkmaz... sonra gölge olarak kalkar ("Senin yüzünden."). Ardından suçluluk gelir: sesler her yönden, giderek daha sık ve daha yüksek konuşur ("Ece öldü.", "Senin yüzünden öldü.", "Yavaşlamadın.", "Frene basmadın.", "Onu sen bindirdin.", "Katil."). Alihan "Hayır... Hayır, ben..." diye kekeler ve sonunda bütün sesler üst üste biner. (Bu ses yalan söylüyor: oyunun sonunda Ece'nin yaşadığı ortaya çıkar.) Görüş çemberi kapanır, kalp atışı yükselir, parlayan gözler yaklaşır ve devrik motorun farı her yeri beyaza boğar. Alihan yatağında uyanır, nefes nefese ayağa fırlar. Sesler sırayla çalar (müzik seslere yer açar, kazadan önce susar) ve her sesli cümlenin altyazısı vardır. Oyun boyunca konuşan her şey (fısıltılar, düşmanın "Alihan!" bağırışı, hikâye cümleleri) tek bir **ses kanalından** öncelikle çalar: önemli olan önemsizi keser, önemsiz olan bekler ya da atlanır; iki cümle hiç üst üste binmez (`Audio/AudioManager.PlayVoice`). Yalnızca kabusun sonundaki suçluluk korosu bilerek üst üste konuşur. Bölümü yeniden başlatınca kabus atlanır.
- **Kaza kavşağı**: son bölümdeki kavşak kabustaki sokağın aynısıdır: iki şeritli yol, kesik orta çizgi, yaya geçitleri, arabanın indiği yan yol, dükkânlar ve sokak lambaları (aynı harf karakterleriyle çizilir). Kavşağın ortasında fren izleri, kaldırımın köşesinde taze çiçekler ve kırmızı camlı mumlar durur. Alihan ilk kez durup bakar: "Burada oldu. Biri buraya taze çiçek bırakmış." Yalancı ses hemen ekler: "Çiçekler kimin için sanıyorsun?"
- **Yalan söyleyen ses**: fısıltılar bölüm bölüm Ece hakkında daha büyük yalanlar söyler: "Acıdığı için yazıyor", "Mesajları eski", "O numara artık kullanılmıyor", "Ece o gece kalkmadı", "Orada kimse yok". Ece'nin her mesajından sonra ses araya girip cevap verir, ama ancak mesaj ekrandan kalkıp oyuncu onu okuduktan ~2 saniye sonra (`Pickup.cs` → `DespairWhispers.SayAfterReading`; hikâye yazısının ekranda olup olmadığını `CollectionTracker.IsStoryShowing` söyler). Oyuncu bir an Ece'nin öldüğünden şüphelenir. Finalde Ece'nin evinin kapısını çalarsın: ilk çalışta kimse açmaz ve ses "Kimse açmayacak... Gördün mü? Dön artık." der. Tekrar çalınca üst kattaki odasının ışığı söner, içeriden merdiven inen adımlar duyulur, sundurma lambası yanar, kilit döner ve kapı açılır: Ece kapıdadır, bileği alçıda. Sesler susar, sokaktaki gölgeler dağılır (`World/EceDoor.cs`). Sonra her yalan tek tek çürür: telefon şarjdaymış, çiçekleri Ece her ay bırakıyormuş. Oyunun sürprizi "Ece ölmüş" değil, "umutsuzluk sana yalan söylüyormuş" olur.
- **Umut kendiliğinden azalır** (saniyede 0,9). Oyalanmak da bir risktir.
- **Görüş çemberi**: Alihan yalnızca çevresindeki bir daireyi görür, dışı neredeyse siyahtır. Umut azaldıkça daire daralır (umut %100'de 15 birim, %0'da 1,7 birim). Selektör daireyi bir anlığına açar. Lamba ışığı umudun verdiğine +2 birim ekler (ve daire 5 birimin altına düşmez), böylece lambanın yanında umut dolarken daire de gözle görülür büyür (`Hope/DespairVision.TargetRadius`).
- **Fısıltılar**: umut %65'in altına inince Alihan'ın kafasındaki sesler konuşmaya başlar. Umut azaldıkça sıklaşır ve yükselirler. Sözler ekranda da belirir, yani ses kapalıyken de anlaşılır.
- **Umutsuzluk dalgası** düzenli aralıklarla gelir. Önce bir boru sesi uyarır, sonra umut hızla düşer ve karanlıktaysan yakındaki gölgeler yerini sezer. Yanan bir lambanın ışığı dalgadan korur.
- **Lambalar** yakılabilir. Işığı "Fısıltı" gölgelerinin yolunu keser, yanında umut en fazla %70'e kadar dolar ve son yakılan lamba kontrol noktası olur.
- **Anılar** (fotoğraf, not, bilet) umut verir ve hikâyeyi anlatır. Kapılar bölümdeki bütün anıları ister (sayı haritadan sayılır, eksik anıyla kapı açılmaz).
- **Mesajlar** Ece'den gelir ve büyük miktarda umut verir. **Kedinin** yanında durmak da umut verir.
- **Kırık zemin / çukur**: üstünden atılarak geçilir. Umudun azsa atılışın kısalır ve geçemezsin.
- Umudun biterse ceza yok: "Biraz dinlen." ekranı çıkar ve son lambadan devam edersin.
- **Bölüm 1, Ev (03:00)**: tüm mekanikleri sırayla öğreten ev. Alihan'ın odası (yatağın üstünde Kuzgun posteri, ekranı açık bilgisayar, yerde kıyafetler, halı, gardırop), koridor (askılıkta artık takmadığı kask, aile fotoğrafı, tablo, saat), salon (televizyon, koltuk, halı, kitaplık, perdeli pencereler), mutfak (lavabolu ve ocaklı tezgâh, annesinin notu yapışık buzdolabı, iki tabaklı masa) ve giriş (askılıkta Kuzgun'un kaskı, ayakkabılık). Duvara dayalı eşyalar yalnızca odanın üst duvarına konur (çizimler önden görünüşlü), koltuk televizyona döner ve her odanın ortası yürümek için boş kalır.
- **Bölüm 2, Okul (03:40)**: uzun koridor, sınıflar, kütüphane ve spor salonu. Sınıflarda kara tahta ("YARIN SINAV"), Türk bayrağı, pano, öğretmen masası ve sandalyeli sıralar; koridorda dolaplar ve duyuru panoları; kütüphanede uzun kitap rafları ve "KÜTÜPHANE" tabelası; spor salonunda saha çizgileri, basket potası ve bank; öğretmenler odasında pano ve kitaplık. Çökmüş zemini atılarak geç ya da spor salonundan dolaş.
- **Bölüm 3, Metro (04:15)**: "SELVİ" istasyonu. Turnikeli bilet salonu, beton peronlar, peron kenarında sarı uyarı şeridi, traversli raylar, krem fayanslı duvarlarda istasyon tabelaları, ışıklı **ApexTFT** reklam panoları (logo ve tarayıcı adres çubuğu), hat haritası, saat, yeşil "ÇIKIŞ" tabelası ve rayda karanlık duran son tren. Peronlar yer yer çökmüş, taraf değiştirmek için rayların üstündeki metal bakım geçidinden geçilir.
- **Bölüm 4, Sokak (04:50 → şafak)**: sokak, park, kaza kavşağı (park etmiş arabalar siper olur, açık bir rögar kapağının üstünden atılmak gerekir) ve Ece'nin sokağı. İlerledikçe gökyüzü aydınlanır. Sokağın sonunda Ece'nin evi durur (kiremit çatı, baca, ışığı yanan pembe perdeli oda, 7 numaralı ahşap kapı, saksı): çıkış bir kapı değil, kapıyı çalmaktır.
- Her bölüm hikâye sayfalarıyla açılır, oyun bir final sahnesiyle biter. Ana menüdeki **Devam et** son ulaşılan bölümden başlatır.

## Rubrik Eşleştirmesi

| Kriter | Nerede / Nasıl |
|---|---|
| **Core gameplay & mechanics** | Umut sistemi (`Scripts/Hope/HopeSystem.cs`, `HopeConfig.cs`); hareket, atılış ve input buffer (`Player/PlayerMotor.cs`); selektör / ışık patlaması (`PlayerFlare.cs`); ışığı kısma ve gizlilik (`PlayerDim.cs`, `PlayerNoiseEmitter.cs`); lamba, kontrol noktası, kapı, anı, çukur (`Scripts/World/`); umutsuzluk dalgası (`World/DespairWave.cs`); umuda bağlı görüş çemberi (`Hope/DespairVision.cs`) |
| **NPC / AI (25)** | Durum makinesi `AI/StateMachine.cs`; ortak temel `AI/EnemyBrain.cs` (Devriye, Şüphelen, Kaç). **Algı** `AI/Perception2D.cs`: görüş konisi, raycast ile görüş hattı, oyuncunun ışık yarıçapına bağlı görünürlük, 0..1 farkındalık, duyma (`Core/NoiseSystem.cs`; ses duvarın içinden geçmez, kapı ve koridorlardan dolaşarak yayılır: `PathGrid.SoundDistance` ızgarada genişlik öncelikli arama yapar ve yol sesin menzilinden uzunsa düşman duymaz, böylece duvarın arkasındaki sese gidilmez), hafıza. **Yol bulma** `Pathfinding/AStarPathfinder.cs`: Tilemap ızgarasında 8 yönlü A*, binary heap, köşe kesmeme, yol yumuşatma, hedefe ulaşılamıyorsa en yakın noktaya gitme; ışıklı hücreler Fısıltılar için yasak, Ağırlık için cezalı (`PathGrid.cs`); itilebilir kutular ve kapılar dinamik engel. **Fısıltı** (`AI/Whisper/`): oyuncunun gideceği yere koşup önünü keser, görünce yakındaki düşmanları çağırır (sürü avı), yapışıp umudunu emer, ışıktan kaçar. **Ağırlık** (`AI/Weight/`): mesafe korur, ateş hattı olan nokta seçer, hedefin ilerisine nişan alıp fırlatır, canı azalınca yardım çağırır ve kaçar. **Oyun içi AI görünümü (F1)** (`AI/AIDebugView.cs`): her düşmanın görüş konisi (oyuncunun ışığıyla uzayan gerçek menzili), görüş ışını (duvar keserse gri), kalan A* yolu, devriye rotası, son gördüğü yer, ses halkaları, durum adı ve farkındalık barı; renk duruma göre değişir. |
| **Level design** | Bölüm 1'in açılışı: dükkânlı bir gece sokağı (yol, kaldırım ve yaya geçidi harf karakterleriyle çiziliyor; sokağa bakan duvarlar kendiliğinden vitrin, kapı, kepenk, tabela ve çatıya dönüşüyor: `SceneFactory.WallTile`). Metroda ray, peron kenarındaki sarı şerit, bakım geçidi ve fayans duvar karoları da komşu hücrelere bakılarak seçiliyor (`SceneFactory.PitTile`, `FloorTileAt`); bütün süsler `LevelDefinition.Decor` listesinden yerleştiriliyor: `OnWall` (duvardaki tablo, pencere, tabela), `Prop` (Obstacles katmanında çarpışmalı eşya: koltuk, buzdolabı, raf; `PathGrid` bunları engel sayar, gölgeler etrafından dolaşır) ve `OnFloor` (halı, saha çizgileri, merdiven) ve onu yöneten `World/NightmarePrologue.cs` (koşulan ama ulaşılamayan motor, konuşma balonları `UI/SpeechBubble.cs`, yağmur, kavşakta çarpışma, kıvılcımla kayan motor ve savrulan Ece, kazaya kayan kamera ve görüş çemberi, umudu düşürerek var olan sistemlerle karanlık/fısıltı/kalp atışı, beyaz flaşla yatakta uyanma); son bölümde kaza kavşağı (`World/StoryTrigger.cs`); Karakter ızgarasıyla tanımlı 4 bölüm (`Editor/Builders/LevelDefinitions.cs`): öğretici akış, cam arkasındaki gölge (görüşü öğretir), seçimli lamba yakma, umuda bağlı çukur geçişi, kısa-riskli / uzun-güvenli yol seçimi (okul), taraf değiştirme (metro) |
| **Game feel / juice** | Ekran sarsıntısı (`CameraSystem/CameraShake.cs`), hit-stop (`Core/HitStop.cs`), parçacıklar, atılış izi, ileriye bakan kamera, vuruşta beyaz parlama, ivme eğrileri |
| **Audio** | Müzik ve 25+ efekt (kodla sentezlendi); kabus müziği (alçak bir uğultu), yağmur, rölantideki ve gaz açan motor, korna, ıslak asfaltta fren, çarpışma (gümleme, ezilen metal, metal çınlaması, dağılan cam), asfaltta sürtünen metal, yere düşüş, stop eden motor, kabusun sonundaki suçluluk korosu (sentezlenmiş 8 cümle, sağdan soldan, giderek sıklaşan), yükselen gerilim sesi ve uyanınca nefes nefese kalma (rezonatörlerden geçen gürültüyle soluma); Türkçe cümleleri fısıldayan formant sentezleyici (`Editor/Builders/WhisperSynth.cs`) ve umuda bağlı fısıltılar (`Hope/DespairWhispers.cs`); umuda bağlı low-pass filtre ve kalp atışı (`Hope/HopeAudio.cs`); mesafe ve pan ile konumsal SFX (`Audio/AudioManager.cs`) |
| **Visuals / Polish** | URP 2D ışıklar, görüş çemberi için özel shader (`Shaders/DespairVision.shader`), umuda bağlı doygunluk ve vinyet (`Hope/HopePostProcessing.cs`), şafak geçişi (`World/DawnController.cs`), animator ile karakter animasyonları |
| **UI / UX** | Ana menü, kayıtlı bölümden devam (`Core/GameProgress.cs`), daktilo efektli hikâye sayfaları (`UI/StoryCardUI.cs`), ekranda fısıltı yazıları (`UI/WhisperTextUI.cs`), ayarlar (müzik/efekt sesi, kaydedilir), kontroller, emeği geçenler, duraklatma, dinlenme ekranı, sabah ekranı (gün doğumunda Alihan, Ece ve tamir edilmiş Kuzgun'un koddan çizilmiş fotoğrafı, yazılar fotoğrafın üstünde: `ArtGenerator.MorningPhoto`), HUD (umut barı, anılar, saat, atılma ve Selektör bekleme süresi daireleri), etkileşim ipuçları, gamepad ile menü gezintisi |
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
