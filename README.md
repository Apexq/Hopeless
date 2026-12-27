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
| **Fener darbesi**: gölgelere hasar verir, umut harcamaz | Sol tık / J | X (West) |
| Selektör: ışık patlaması (çevredeki gölgeleri yaralar ve kaçırır, umut harcar) | F / Sağ tık | RB |
| Işığını kıs, sessiz yürü (basılı tut) | Sol Shift | LT |
| Etkileşim (lamba, kapı, konuşma) | E | Y (North) |
| Duraklat | Esc / P | Start |
| AI görünümü (düşmanların ne düşündüğü) | F1 | Select |

## Oynanış

- **Açılış kabusu (kaza gecesi)**: oyun oynanabilir bir kabusla başlar. Yağmurlu bir gece sokağında (iki şeritli yol, kesik orta çizgi, kaldırımlar, sokak lambaları, ışığı yanan ve kepenkleri inmiş dükkânlar, yaya geçitli bir kavşak) Kuzgun motoru çalışır hâlde bekler ve üstünde... o geceki Alihan'ın kendisi oturur, arkasında da Ece. Alihan irkilip zıplar ("!") ve kafasının üstündeki konuşma balonunda "Kuzgun?! O... ben miyim?" der: o geceyi dışarıdan, bir daha izlemektedir. Ece kendi balonunda motoru süren Alihan'a "Hadi Alihan! Daha hızlı!" diye güler. Kazadan önce hiç ses yoktur: Alihan'ın ve Ece'nin sözleri yalnızca balonla görünür (Ece'yi sentez bir sesle seslendirmek yerine), kafasındaki sesler ancak kazadan sonra "Senin yüzünden." ile başlar. Rüyadaki gibi bacakları ağırdır; kabusta atılamaz ve Selektör yakamaz. Yaklaştıkça motor kayarak uzaklaşır. Tam yetiştiğinde Ece "Alihan... yavaşla." der ve motor son gazla fırlar. Yan yoldan gümüş rengi bir araba iner (`World/Nightmare/DreamCar.cs`): farları karanlıkta uzaktan görünür, korna çalar, frenleri kilitlenir ve Kuzgun'a çarpar. Kaputu ezilir, ön camı çatlar, bir farı söner; kayarak yan durur ve kırmızı fren lambaları yanık kalır. Motor yan yatıp kıvılcımlar saçarak asfaltta kayar, iki Alihan'ın gözü önünde o geceki Alihan ve Ece yola savrulur; geriye yalnızca yağmur ve stop eden motor kalır. O geceki Alihan solup kaybolur, Ece kalkmaz... sonra gölge olarak kalkar ("Senin yüzünden."). Ardından suçluluk gelir: sesler her yönden, giderek daha sık ve daha yüksek konuşur ("Ece öldü.", "Senin yüzünden öldü.", "Yavaşlamadın.", "Frene basmadın.", "Onu sen bindirdin.", "Katil."). Alihan "Hayır... Hayır, ben..." diye kekeler ve sonunda bütün sesler üst üste biner. (Bu ses yalan söylüyor: oyunun sonunda Ece'nin yaşadığı ortaya çıkar.) Görüş çemberi kapanır, kalp atışı yükselir, parlayan gözler yaklaşır ve devrik motorun farı her yeri beyaza boğar. Alihan yatağında uyanır, nefes nefese ayağa fırlar. Sesler sırayla çalar (müzik seslere yer açar, kazadan önce susar) ve her sesli cümlenin altyazısı vardır. Oyun boyunca konuşan her şey (fısıltılar, düşmanın "Alihan!" bağırışı, hikâye cümleleri) tek bir **ses kanalından** öncelikle çalar: önemli olan önemsizi keser, önemsiz olan bekler ya da atlanır; iki cümle hiç üst üste binmez (`Audio/AudioManager.PlayVoice`). Yalnızca kabusun sonundaki suçluluk korosu bilerek üst üste konuşur. Bölümü yeniden başlatınca kabus atlanır.
- **Kaza kavşağı**: son bölümdeki kavşak kabustaki sokağın aynısıdır: iki şeritli yol, kesik orta çizgi, yaya geçitleri, arabanın indiği yan yol, dükkânlar ve sokak lambaları (aynı harf karakterleriyle çizilir). Kavşağın ortasında fren izleri, kaldırımın köşesinde taze çiçekler ve kırmızı camlı mumlar durur. Alihan ilk kez durup bakar: "Burada oldu. Biri buraya taze çiçek bırakmış." Yalancı ses hemen ekler: "Çiçekler kimin için sanıyorsun?"
- **Yalan söyleyen ses**: fısıltılar bölüm bölüm Ece hakkında daha büyük yalanlar söyler: "Acıdığı için yazıyor", "Mesajları eski", "O numara artık kullanılmıyor", "Ece o gece kalkmadı", "Orada kimse yok". Ece'nin her mesajından sonra ses araya girip cevap verir, ama ancak mesaj ekrandan kalkıp oyuncu onu okuduktan ~2 saniye sonra (`Pickup.cs` → `DespairWhispers.SayAfterReading`; hikâye yazısının ekranda olup olmadığını `CollectionTracker.IsStoryShowing` söyler). Oyuncu bir an Ece'nin öldüğünden şüphelenir. Finalde Ece'nin evinin kapısını çalarsın. Yaklaşınca kamera eve döner, kapının çevresi parlar, yanında kapı çalan bir el ve büyük bir "[E] KAPIYI ÇAL" kutusu belirir (anılar eksikse kutu "ÖNCE ANILARINI TOPLA (2/3)" der). E'ye basınca Alihan kapıya yürür ve üç kez vurur: "TAK! TAK! TAK!", kapı sarsılır, halkalar yayılır (`World/DoorKnockView.cs`, `UI/SoundWords.cs`). Sahne boyunca gölgeler yalnızca izler, dalga gelmez. İlk çalışta kimse açmaz ve ses "Kimse açmayacak... Gördün mü? Dön artık." der; Alihan "Hayır. Bir daha çalacağım." diye cevap verir ve kutu "BİR DAHA ÇAL" olur. Tekrar çalınca üst kattaki odasının ışığı söner, içeriden merdiven inen adımlar duyulur, sundurma lambası yanar, kilit döner ve kapı açılır: Ece kapıdadır, bileği alçıda. Sesler susar, sokaktaki gölgeler dağılır (`World/EceDoor.cs`). Sonra her yalan tek tek çürür: telefon şarjdaymış, çiçekleri Ece her ay bırakıyormuş. Oyunun sürprizi "Ece ölmüş" değil, "umutsuzluk sana yalan söylüyormuş" olur.
- **Fener darbesi (hasar)**: Alihan, Kuzgun'un farından yaptığı feneri savurur. Menzildeki en yakın gölgeye kendiliğinden nişan alır, hasar verir ve geri savurur; vurulan gölge kısa süre **sendeler** (kovalaması ya da sarılması kesilir). Seni henüz fark etmemiş gölgeye iki kat işler, yani sessiz yaklaşmak ödüllendirilir. Duvarın, kapının, camın arkasına işlemez. Ağırlık'ın fırlattığı kara düşünceleri havada kırar. Canı biten gölge **dağılır** ve geride Alihan'a uçan küçük bir umut ışığı bırakır. Fısıltı'nın canı 3, Yalan'ınki 4, Ağırlık'ınki 5'tir; vurulunca başlarının üstünde can barı görünür, dövüşmezken yavaşça iyileşirler. Darbe umut harcamaz ama ses çıkarır; Selektör umut harcar ama çevredekilerin hepsini yaralar ve kaçırır.
- **Üç farklı gölge**: **Fısıltı** seni arar, kovalar, üstüne sıçrar ve sarılır; **Ağırlık** uzak durup kara düşünceler fırlatır; **Yalan** ise pusuya yatar. Yalan, Ece'den gelmiş bir mesaj gibi yerde parlayan telefon kılığındadır; onu ele veren tek şey ekranının ara ara kızarmasıdır. Yaklaşınca kendini gösterir, kısa süre titreyip düz bir çizgide üstüne atılır ("Kandırdım seni."). Atılarak ya da yana çekilerek kaçılır; ıskalayınca yorulur ve vurmak için fırsat doğar. Sonra göremeyeceğin bir yere kaçıp yeniden telefon olur. Kılıktayken ve yorgunken iki kat hasar alır; Selektör onu güvenli mesafeden ortaya çıkarır, Karabaş ise kokusunu alır.
- **Saldırı uyarısı**: her gölge saldırmadan önce aynı işareti verir: çevresinde kırmızı bir halka kapanır ve başının üstünde büyük bir "!" belirir (`AI/AttackWarning.cs`). Halka karanlığın üstüne çizilir, yani umut azken de görünür. Halka kapanınca saldırı gelir. Fısıltı halka kapanırken tıslar, sonra düz bir çizgide sıçrar: yana çekilerek ya da atılarak kaçılır, ıskalayınca kısa süre savunmasız kalır, uyarı sırasında vurulursa saldırısı kesilir. Yakalarsa ekranın kenarları kırmızı atar ve "FISILTI SANA SARILDI!" kutusu nasıl kurtulacağını söyler (`UI/HeldWarningUI.cs`).
- **Zorluk**: bölümlerde sırayla 5, 7, 9 ve 10 Fısıltı vardır. Fısıltı yakalayınca 18, sarılı kaldıkça saniyede 18 umut alır; Ağırlık'ın kara düşüncesi 18, Yalan'ın atılışı 27. Hepsi `Data/` klasöründeki config dosyalarından değiştirilir.
- **Gecenin insanları (dost NPC'ler)**: her biri kendi durum makinesiyle yaşar, A* ile yürür, gölgeleri görüş hattıyla fark eder. **Nermin Teyze** (ev, komşu), **Bekçi Salih** (okul, koridoru gezer ve gölgelere fenerle saldırır), **Elif Hoca** (öğretmenler odası, telafi sınavını söyler), **Gül Abla** (metro bilet salonu, çocuğun yerini söyler), **Deniz** (kayıp eşya bürosundaki çocuk; konuşunca peşine takılır, yukarıdaki lambaya ulaştırınca büyük umut verir; isteğe bağlı), **Karabaş** (parktaki köpek; peşinden gelir, gölgeleri havlayıp ısırarak kovar) ve **Fırıncı Kemal** (Ece'nin sokağı). Konuşmak umut verir ve söyledikleri, yalancı sesin söylediklerini çürütür.
- **Umut kendiliğinden azalır** (saniyede 0,9). Oyalanmak da bir risktir.
- **Görüş çemberi**: Alihan yalnızca çevresindeki bir daireyi görür, dışı neredeyse siyahtır. Umut azaldıkça daire daralır (umut %100'de 15 birim, %0'da 1,7 birim). Selektör daireyi bir anlığına açar. Lamba ışığı umudun verdiğine +2 birim ekler (ve daire 5 birimin altına düşmez), böylece lambanın yanında umut dolarken daire de gözle görülür büyür (`Hope/DespairVision.TargetRadius`).
- **Fısıltılar**: umut %65'in altına inince Alihan'ın kafasındaki sesler konuşmaya başlar. Umut azaldıkça sıklaşır ve yükselirler. Sözler ekranda da belirir, yani ses kapalıyken de anlaşılır.
- **Umutsuzluk dalgası** düzenli aralıklarla gelir (`World/DespairWave.cs`). Önce 5 saniye uyarır: siren, uğultu ve hızlanan davullar yükselir, müzik kısılır, yer titrer, ekranın bir yanından içinde gözler ve bir yüz olan kara bir duman duvarı yaklaşır, uğultu daha alçakken bir ses "Kaçamazsın." der. Üstteki kutu kalan süreyi gösterir ve bir lambaya sığınmasını söyler (`UI/WaveWarningUI.cs`); lambayı bulmak oyuncunun işidir. Sonra yüz çığlıkla üstüne atılır ve duman Alihan'ın çevresindeki küçük çember dışında her yeri kaplar (`World/DespairWaveView.cs`): dalganın içinde kalabalık fısıldar ve ses iki kez daha konuşur ("Işık yok.", "Sabah olmayacak."); o konuşurken uğultu geri çekilir ki sözler duyulsun. Umut hızla düşer ve karanlıktaysan yakındaki gölgeler yerini sezer. Yanan bir lambanın ışığı dalgadan korur: duman geri çekilir, kutu "IŞIK SENİ KORUYOR" der.
- **Lambalar** yakılabilir. Işığı "Fısıltı" gölgelerinin yolunu keser, yanında umut en fazla %70'e kadar dolar ve son yakılan lamba kontrol noktası olur.
- **Anılar** (fotoğraf, not, bilet) umut verir ve hikâyeyi anlatır. Kapılar bölümdeki bütün anıları ister (sayı haritadan sayılır, eksik anıyla kapı açılmaz).
- **Mesajlar** Ece'den gelir ve büyük miktarda umut verir. **Kedinin** yanında durmak da umut verir.
- **Kırık zemin / çukur**: üstünden atılarak geçilir. Umudun azsa atılışın kısalır ve geçemezsin.
- Umudun biterse ceza yok: "Biraz dinlen." ekranı çıkar ve son lambadan devam edersin.
- **Bölüm 1, Ev (03:00)**: tüm mekanikleri sırayla öğreten ev. Alihan'ın odası (yatağın üstünde Kuzgun posteri, ekranı açık bilgisayar, yerde kıyafetler, halı, gardırop), koridor (askılıkta artık takmadığı kask, aile fotoğrafı, tablo, saat), salon (televizyon, koltuk, halı, kitaplık; koridora bakan duvarlarda pencere yerine ApexTFT posterleri), mutfak (lavabolu ve ocaklı tezgâh, annesinin notu yapışık buzdolabı, iki tabaklı masa) ve giriş (askılıkta Kuzgun'un kaskı, ayakkabılık). Duvara dayalı eşyalar yalnızca odanın üst duvarına konur (çizimler önden görünüşlü), koltuk televizyona döner ve her odanın ortası yürümek için boş kalır.
- **Bölüm 2, Okul (03:40)**: uzun koridor, sınıflar, kütüphane ve spor salonu. Sınıflarda kara tahta ("YARIN SINAV"), Türk bayrağı, pano, öğretmen masası ve sandalyeli sıralar; koridorda dolaplar ve duyuru panoları; kütüphanede uzun kitap rafları ve "KÜTÜPHANE" tabelası; spor salonunda saha çizgileri, basket potası ve bank; öğretmenler odasında pano ve kitaplık. Çökmüş zemini atılarak geç ya da spor salonundan dolaş.
- **Bölüm 3, Metro (04:15)**: "SELVİ" istasyonu. Turnikeli bilet salonu, beton peronlar, peron kenarında sarı uyarı şeridi, traversli raylar, krem fayanslı duvarlarda istasyon tabelaları, ışıklı **ApexTFT** reklam panoları (logo ve tarayıcı adres çubuğu), hat haritası, saat, yeşil "ÇIKIŞ" tabelası ve rayda karanlık duran son tren. Peronlar yer yer çökmüş, taraf değiştirmek için rayların üstündeki metal bakım geçidinden geçilir.
- **Bölüm 4, Sokak (04:50 → şafak)**: sokak, park, kaza kavşağı (park etmiş arabalar siper olur, açık bir rögar kapağının üstünden atılmak gerekir) ve Ece'nin sokağı. İlerledikçe gökyüzü aydınlanır. Sokağın sonunda Ece'nin evi durur (kiremit çatı, baca, ışığı yanan pembe perdeli oda, 7 numaralı ahşap kapı, saksı): çıkış bir kapı değil, kapıyı çalmaktır.
- Her bölüm hikâye sayfalarıyla açılır, oyun bir final sahnesiyle biter. Ana menüdeki **Devam et** son ulaşılan bölümden başlatır.

## Rubrik Eşleştirmesi (2D track, 100 puan)

Dosya yolları `Assets/_Project/Scripts/` klasörüne göredir; `Editor/`, `Data/` ve `Shaders/` ile başlayanlar `Assets/_Project/` altındadır.

| # | Kriter | Puan | Oyundaki karşılığı |
|---|---|---|---|
| 1 | **NPC and enemy AI** | 25 | 3 düşman türü ve 7 dost NPC, durum makinesi, menzil + görüş hattı (raycast), ızgarada A*, ayarlar ScriptableObject'te |
| 2 | **Player control and game feel** | 15 | Input System, ivme eğrisi, tuş hafızası (input buffer), ekran sarsıntısı, hit-stop; kontroller oyunda anlatılır |
| 3 | **Core loop and game state** | 10 | Kazanma ve kaybetme, ana menü, duraklatma, dinlenme (game over), yeniden başlatma; hepsini `GameStateManager` yönetir |
| 4 | **Level design** | 10 | Tilemap ile 4 bölüm, artan zorluk, ışıkla yönlendirme |
| 5 | **2D physics and interaction** | 8 | Rigidbody2D, trigger'lar, çarpışma katmanları; lamba, kapı, anı, çukur, kutu, mermi |
| 6 | **UI and HUD** | 8 | Olaylarla güncellenen HUD, klavye ve gamepad ile gezilen menüler |
| 7 | **Visuals and animation** | 7 | Geçişli Animator, parçacıklar, 2D ışıklar, tek elden çıkmış çizim tarzı |
| 8 | **Audio** | 5 | Müzik, efektler, konuşan fısıltılar, menüde ses ayarı |
| 9 | **Code architecture** | 7 | Tek işli bileşenler, ScriptableObject verisi, olaylar ve arayüzler, Git geçmişi |
| 10 | **Build, stability and performance** | 5 | Windows build'i |

### 1. NPC and enemy AI (25)

Her karakter aynı `AI/StateMachine.cs` üzerinde çalışır. **F1** tuşu oyun içinde görüş konisini, görüş ışınını, A* yolunu ve o anki durumu gösterir (`AI/AIDebugView.cs`).

| Karakter | Durumlar | Ayırt edici davranış |
|---|---|---|
| **Fısıltı** (`AI/Whisper/`) | Devriye, Şüphelen, Kovala, Sıçra, Sarıl, Kaç, Sendele, Dağıl | Oyuncunun gideceği yere koşup önünü keser, görünce yakındakileri çağırır, ışıktan kaçar |
| **Ağırlık** (`AI/Weight/`) | Devriye, Şüphelen, Mesafe koru, Fırlat, Kaç, Sendele, Dağıl | Uzak durur, ateş hattı olan nokta seçer, hedefin ilerisine nişan alır, canı azalınca yardım çağırıp kaçar |
| **Yalan** (`AI/Lie/`) | Kılık, Atıl, Yorul, Saklan, Sendele, Dağıl | Yerde telefon gibi pusuya yatar; saklanacak yeri 16 yön × 2 mesafe deneyip puanlar |
| **Dost NPC'ler** (`AI/Npc/`) | Gezin, Konuş, Takip et, Kork, Koru | Siviller gölgeden ışığa kaçar, bekçi ve köpek saldırır; fark koddan değil `NpcConfig` dosyalarından gelir |

- **Algı** (`AI/Perception2D.cs`): menzil, görüş konisi, raycast ile görüş hattı, oyuncunun ışığına bağlı görünürlük, 0..1 farkındalık, hafıza. Dost NPC'ler gölgeleri menzil + raycast ile fark eder (`AI/Npc/NpcSenses.cs`).
- **Duyma** (`Core/NoiseSystem.cs`): ses duvarın içinden geçmez, kapı ve koridorlardan dolaşır; `PathGrid.SoundDistance` ızgarada genişlik öncelikli arama yapar.
- **Yol bulma** (`Pathfinding/AStarPathfinder.cs`, `PathGrid.cs`): 8 yönlü A*, binary heap, köşe kesmeme, yol yumuşatma, ulaşılamayan hedefte en yakın nokta. Işıklı hücreler Fısıltı'ya yasak, Ağırlık'a cezalıdır. Kapılar ve itilebilir kutular hareketli engeldir (`DynamicObstacle.cs`).
- **Ayarlar**: `Data/WhisperConfig`, `WeightConfig`, `LieConfig`, `NpcCivilianConfig`, `NpcChildConfig`, `NpcGuardConfig`, `NpcDogConfig`.

### 2. Player control and game feel (15)

- Bütün girdi tek sınıftan, Input System ile okunur: klavye, fare ve gamepad (`Player/PlayerInputReader.cs`).
- İvme eğrisiyle hızlanan hareket; kısa dokunulmazlık veren ve erken basılan tuşu hatırlayan atılış (`Player/PlayerMotor.cs`). Değerler `Data/PlayerMovementConfig` dosyasındadır.
- Fener darbesi: menzil, açı ve engel kontrolü, geri savurma, tuş hafızası (`Player/PlayerAttack.cs`). Selektör (`PlayerFlare.cs`), ışığı kısma (`PlayerDim.cs`).
- Ekran sarsıntısı (`CameraSystem/CameraShake.cs`), hit-stop (`Core/HitStop.cs`), atılış izi, ileriye bakan kamera (`CameraSystem/CameraFollow2D.cs`).
- Kontroller ana menüdeki **Kontroller** ekranında ve ilk bölümdeki ipuçlarında (`World/TutorialHint.cs`) anlatılır.

### 3. Core loop and game state (10)

- **Amaç**: anıları topla, kapıları aç, Ece'nin evine ulaş. **Kazanma**: Ece'nin kapısını çalmak (`World/EceDoor.cs`). **Kaybetme**: umudun bitmesi; "Biraz dinlen." ekranından son lambaya dönülür.
- `Core/GameStateManager.cs` geçişlerin tek yeridir: Oynanıyor, Duraklatıldı, Hikâye, Dinleniyor, Bölüm bitti, Zafer. Öbür sistemler yalnızca olay gönderir.
- Ana menü, kayıtlı bölümden **Devam et** (`Core/GameProgress.cs`), duraklatma, bölümü yeniden başlatma, menüye dönüş.
- Merkezdeki mekanik umuttur (`Hope/HopeSystem.cs`): hem can hem ışıktır, kendiliğinden azalır ve görüş çemberini belirler (`Hope/DespairVision.cs`).

### 4. Level design (10)

- Bölümler karakter ızgarası olarak yazılır (`Editor/Builders/LevelDefinitions.cs`) ve Tilemap'e dönüştürülür (`Editor/Builders/SceneFactory.cs`).
- Zorluk: Fısıltı sayısı 5, 7, 9, 10 diye artar; yeni düşmanlar ve engeller sırayla gelir.
- Yönlendirme yazıyla değil mekânladır: yolun belli olmadığı yerlerde (okulda çöken koridor, metroda çöken peron) yerde parlayan yeşil acil çıkış okları karanlıkta uzaktan görünür (`LevelDefinition.Guide`); lambaların ışığı ve odaların düzeni de yolu gösterir. Ev öğretir (cam arkasındaki gölge görüşü tanıtır), okul kısa-riskli / uzun-güvenli yol seçtirir, metro taraf değiştirmeyi ister, sokak kazanın olduğu kavşaktan geçer. İpucu yazıları yalnızca tuşları ve yeni mekanikleri tanıtır, yol tarif etmez.
- Açılış, oynanabilir bir kabustur (`World/Nightmare/`).

### 5. 2D physics and interaction (8)

- Oyuncuda ve mermide sürekli çarpışma algılama (Continuous) açıktır, hareketli gövdeler Interpolate kullanır. Duvarlar TilemapCollider2D + CompositeCollider2D'dir.
- Katmanlar ayrıdır (Player, Enemy, Projectile, Walls, Doors, Obstacles, Interactable, Triggers) ve çarpışma matrisi kodla kurulur (`Editor/Builders/ProjectConfigurator.cs`).
- Etkileşimli nesneler: yakılan lamba (`World/Lamp.cs`), anı isteyen kapı (`Door.cs`), toplanan anı ve mesaj (`Pickup.cs`), üstünden atılınan çukur (`Pit.cs`), itilebilir kutu, havada kırılabilen mermi (`AI/Weight/DarkThoughtProjectile.cs`).

### 6. UI and HUD (8)

- HUD umudu, anıları, saati ve bekleme sürelerini gösterir; olaylara abonedir, `Update` kullanmaz (`UI/HUDController.cs`). Bekleme daireleri yalnızca dolarken çalışan coroutine'lerdir.
- Menüler açılınca ilk düğmeyi seçer, bu yüzden klavye ve gamepad ile gezilir (`UI/UIPanel.cs`).
- Hikâye sayfaları (`StoryCardUI.cs`), konuşma balonları (`SpeechBubble.cs`), etkileşim ipucu (`InteractionPromptUI.cs`), dalga ve sarılma uyarıları (`WaveWarningUI.cs`, `HeldWarningUI.cs`), düşman can barları (`AI/EnemyHealthBar.cs`).

### 7. Visuals and animation (7)

- Alihan'ın Animator'ı: yürüme ve ağır yürüme blend tree'leri, Atılış, Vurulma, Saldırı durumları ve aralarındaki geçişler (`Player/PlayerAnimator.cs`, `Editor/Builders/AssetFactory.cs`). Gölgeler ve kedi kare animasyonuyla oynar (`Feedback/SpriteFlipbook.cs`).
- Parçacıklar: vuruş, umut kazanma, anı toplama, lamba yakma, Selektör, mermi çarpması, yağmur ve kıvılcım.
- URP 2D ışıklar; görüş çemberi (`Shaders/DespairVision.shader`) ve dalga (`Shaders/DespairWave.shader`) için iki özel shader; umuda bağlı renk ve vinyet (`Hope/HopePostProcessing.cs`); şafak (`World/DawnController.cs`).
- Bütün çizimler aynı üreticiden çıkar, tarz bu yüzden tutarlıdır (`Editor/Builders/ArtGenerator.cs`).

### 8. Audio (5)

- Müzik, efektler ve Türkçe fısıltılar kodla sentezlenir (`Editor/Builders/SoundGenerator.cs`, `WhisperSynth.cs`).
- Efektler mesafeye ve yöne göre duyulur; konuşmalar tek kanaldan öncelikle çalar, üst üste binmez (`Audio/AudioManager.cs`).
- Umut azaldıkça müzik boğuklaşır, kalp atışı yükselir (`Hope/HopeAudio.cs`).
- Ayarlar ekranında müzik ve efekt sesi ayrı ayrı değişir ve kaydedilir (`UI/SettingsPanel.cs`, `Core/GameSettings.cs`).

### 9. Code architecture (7)

- Küçük bileşenler: oyuncu tek sınıf değil, hareket, saldırı, ışık, ses, düşme ve animasyon ayrı bileşenlerdir (`Player/`). Açılış kabusunda her sahne ayrı bir bileşendir (Rüya, Kaza, Çöküş, Uyanış); `NightmarePrologue` yalnızca sırayı yönetir (`World/Nightmare/`).
- Veri ScriptableObject'lerde (`Data/`), sistemler arası iletişim C# olaylarıyla, ortak davranış arayüzlerle: `IState`, `IInteractable`, `IDamageable`, `IRepellable`.
- Her karede `Find` çağrısı yoktur. Kod namespace'lere ayrılmış ve yorumludur; Git geçmişi özellik özellik ilerler.

### 10. Build, stability and performance (5)

- 5 sahne Build Settings'tedir. Build: File → Build Profiles → Windows → Build.
- 27.12.2026 tarihli Windows test build'i beş sahneyi de hatasız açtı: 1280x720, Intel Iris Xe, bölümlerde ortalama 453–490 fps (sahne başına 8 saniyelik ölçüm).

## Proje Yapısı

```
Assets/_Project/
  Scripts/     oyun kodu (AI, Pathfinding, Player, Hope, World, UI, Audio, Core, CameraSystem, Feedback)
  Editor/      "Hopeless" menüsü ve içerik üreticileri (görsel, ses, prefab, sahne)
  Shaders/     görüş çemberi ve umutsuzluk dalgası shader'ları
  Input/       HopelessControls.inputactions
  Data/        ayar dosyaları (HopeConfig, PlayerMovementConfig, WhisperConfig, WeightConfig, LieConfig, NpcCivilianConfig, NpcChildConfig, NpcGuardConfig, NpcDogConfig): Inspector'dan ayarlanabilir
  Generated/   üretilen sprite, ses, tile, materyal, animasyon
  Prefabs/, Scenes/
```

## Emeği Geçenler ve Varlıklar

- Tasarım ve programlama: Beşir Seçilmiş
- Tüm görseller, sesler ve müzik proje içindeki editör kodu tarafından **prosedürel olarak üretildi** (`Editor/Builders/ArtGenerator.cs`, `SoundGenerator.cs`). Asset Store paketi veya hazır kit kullanılmadı.
- Font: Unity'nin yerleşik LegacyRuntime fontu.
- Unity paketleri: Universal RP (2D Renderer), Input System, uGUI.

> Yalnız değilsin. Zor zamanlarda bir arkadaşına, ailene ya da bir uzmana ulaşmak güçlü olmaktır.
