# StreamFit

**Steam Link'in telefon ekranınızı tamamen doldurmasını sağlayın.** StreamFit, Steam Remote Play ile yayın yaparken bilgisayarınızın ekranını telefonunuzun en boy oranına çevirir, yayın bitince eski haline döndürür.

[English](README.md) | Türkçe

## Ne yapar?

Masaüstünüz 16:9'dur. Çoğu telefon daha uzundur (yaklaşık 19.5:9), bu yüzden Steam Link yanlarda siyah bantlar gösterir.

```
Önce                           Sonra (StreamFit ile)
+--------------------------+   +--------------------------+
|##|                    |##|   |                          |
|##|   16:9 görüntü     |##|   |   19.5:9 görüntü tüm     |
|##|                    |##|   |   telefon ekranını kaplar|
+--------------------------+   +--------------------------+
 yanlarda siyah bantlar         bant yok
```

StreamFit, Steam'in yayın günlüğünü izler. Bir oturum başladığında ana ekranı telefonunuza uyan bir çözünürlüğe (örneğin 1920x888) çevirir. Oturum bitince normal çözünürlüğünüzü geri yükler. Standart Windows ekran API'sini kullandığı için her ekran kartıyla çalışır.

## Gereksinimler

- Windows 10 veya 11 (64 bit)
- Bilgisayarda Remote Play'li Steam, telefonda Steam Link uygulaması
- Ekran kartı denetim masasında bir kez eklenmiş özel bir çözünürlük (StreamFit bunun var olup olmadığını algılar ve nasıl ekleneceğini gösterir)

## İndirme

`StreamFit.exe` dosyasını [Releases sayfasından](https://github.com/Wiramuss/StreamFit/releases/latest) indirin. Tek parça ve kendi kendine yeten bir dosyadır; kurulum veya .NET çalışma zamanı gerekmez.

## Hızlı başlangıç

1. `StreamFit.exe` dosyasını çalıştırın.
2. **Cihazlar** sayfasını açın, hazır ayarlardan telefonunuzu seçin (veya ekran boyutunu yazın) ve önerilen yayın çözünürlüklerinden birini seçin.
3. Rozet **Henüz eklenmedi** diyorsa **Nasıl eklenir** düğmesine basın ve ekran kartınıza uygun adımları izleyin. Sonra **Yeniden kontrol et**'e basın. **Şimdi dene (10 sn)** ile güvenle deneyebilirsiniz.
4. **Kurulum rehberi** sayfasını açıp Steam ve Steam Link ayarlarını bir kez yapın.
5. Steam Link'ten bir yayın başlatın. Gerisini StreamFit halleder ve sistem tepsisinde bekler.

İpucu: ilk yayından sonra **Son bağlanan cihazı algıla** düğmesine basın; böylece profil yalnızca o telefona uygulanır.

## Özel çözünürlüğü ekran kartına ekleme

StreamFit'te gördüğünüz sayıları aynen kullanın (örneğin 1920 x 888, 60 Hz veya ekranınızın yenileme hızı).

### NVIDIA
1. NVIDIA Denetim Masası'nı açın (masaüstüne sağ tıklayın). Yoksa Microsoft Store'dan yükleyin.
2. Ekran, Çözünürlüğü değiştir, **Özelleştir...**
3. **Ekran tarafından sunulmayan çözünürlükleri etkinleştir** seçeneğini işaretleyin, sonra **Özel Çözünürlük Oluştur...**
4. Yatay pikseli, dikey satırı ve yenileme hızını girin. Zamanlamayı Otomatik bırakın.
5. **Test**, ardından **Evet**, sonra **Tamam**'a tıklayın.
6. Ekran, **Masaüstü boyutunu ve konumunu ayarla**: Ölçeklendirme modu **En boy oranı**, Ölçeklendirmeyi yapan birim **GPU**. Uygulayın.

### AMD
1. AMD Software: Adrenalin Edition'ı açın.
2. Ayarlar (dişli simgesi), **Ekran**.
3. **Özel Çözünürlükler** yanındaki **Yeni Oluştur**'a tıklayıp uyarıyı kabul edin.
4. Yatay ve dikey çözünürlüğü ile yenileme hızını girip **Kaydet**'e tıklayın.
5. **Ölçeklendirme Modunu** **En boy oranını koru** yapın.

### Intel
1. Intel Graphics Command Center'ı açın (Microsoft Store).
2. **Ekran**, **Özel çözünürlük**.
3. Genişlik, yükseklik ve yenileme hızını girin, **Ekle**'ye tıklayıp uyarıyı kabul edin.
4. Ölçeklendirmeyi **En boy oranını koru** yapın.

## Steam sunucu ayarları (bilgisayarda)

Steam, Ayarlar, Remote Play, **Gelişmiş Sunucu Seçenekleri**:

- **Yayın ekranı çözünürlüğü**: **Sunucuya eşitle**. Sunucu çözünürlüğünü StreamFit kendisi değiştirir; Steam'in kendi özel seçeneği yayından sonra eski haline döndürmez.
- Yenileme hızı: **Sunucuya eşitle**.
- Donanım kodlamasını açın.
- **Ağ trafiğine öncelik ver** seçeneğini açın.

## Steam Link istemci ayarları (telefonda)

Steam Link, Ayarlar, Yayın, **Gelişmiş**:

- Kare hızı sınırı: telefonunuz destekliyorsa 120, desteklemiyorsa 60.
- Bant genişliği sınırı: Wi-Fi 6 veya 5 GHz üzerinde 50 ile 100 Mbps.
- Kalite: Güzel veya Dengeli.

En iyi sonuç için bilgisayarı Ethernet ile, telefonu 5 GHz Wi-Fi'a bağlayın.

## Telefona özel ipuçları

- **Samsung**: Ayarlar, Ekran, **Tam ekran uygulamalar** (eski sürümlerde **Kamera çentikleri**), Steam Link'i tam ekran yapın. **Hareket yumuşaklığı** için Uyarlanabilir veya Yüksek (120 Hz) seçin.
- **iPhone**: yapılacak bir ayar yok. Steam Link ekranı zaten doldurur.

## Sorun giderme

**Siyah bantlar hâlâ duruyor.**
Cihazlar sayfasındaki rozetin "Bu ekranda kullanılabilir" dediğini, Steam'deki yayın ekranı çözünürlüğünün **Sunucuya eşitle** olduğunu ve telefonda tam ekran ayarının açık olduğunu kontrol edin. Durum sayfasında oturumun algılanıp algılanmadığını ve hangi profilin kullanıldığını görebilirsiniz.

**Yayın sırasında bilgisayar ekranım gerilmiş veya garip görünüyor.**
Bu beklenen bir durumdur. Yayın, monitörünüzün gösterdiği aynı ekranı aktarır; bu yüzden yayın sürerken monitör telefonun en boy oranında çalışır. Yayın bitince normale döner.

**Yanlış çözünürlükte kaldım.**
Sistem tepsisindeki simgeye sağ tıklayıp **Çözünürlüğü şimdi geri yükle**'yi seçin veya Durum sayfasındaki aynı düğmeye basın. StreamFit ayrıca kapanırken ve bir sonraki açılışta, çökme veya yeniden başlatma olsa bile, kayıtlı çözünürlüğü geri yükler. Son çare olarak çözünürlüğü Windows Ayarları, Sistem, Ekran bölümünden değiştirin.

**Yayın başlatınca hiçbir şey olmuyor.**
İzlemenin açık olduğundan (Durum sayfası) ve "Steam yayın günlüğü bulundu" ibaresinin yeşil olduğundan emin olun. Günlük, Steam'in `logs` klasöründeki `streaming_log.txt` dosyasıdır.

**Günlük dosyaları nerede?**
`%APPDATA%\StreamFit\streamfit.log` (Ayarlar, Veri klasörünü aç ile açabilirsiniz). Ayarlar aynı klasördeki `settings.json` dosyasındadır.

## Sık sorulan sorular

**Moonlight / Sunshine ile çalışır mı?**
Henüz değil. StreamFit şu an yalnızca Steam Remote Play ve Steam Link'i destekler.

**Oyun ayarlarımı değiştirir mi?**
Hayır. Yalnızca yayın sırasında ana ekran modunu değiştirir ve sonra geri yükler. Masaüstü çözünürlüğünü okuyan oyunlar, oynarken yayın çözünürlüğünü görür.

**Hangi ekran kartları destekleniyor?**
Hepsi. Windows'un `ChangeDisplaySettingsEx` API'sini kullanır. Özel çözünürlüğün kendisi ekran kartınızın denetim masasında eklenir.

**Daha fazla telefon ön ayarı ekleyebilir miyim?**
Evet. `%APPDATA%\StreamFit\presets.json` dosyası oluşturup bir JSON dizisi içine `{ "name": "Telefonum", "width": 2400, "height": 1080 }` gibi kayıtlar ekleyin.

## Kaynaktan derleme

Windows'ta .NET 10 SDK gerekir.

```
dotnet build
dotnet test
dotnet publish src/StreamFit -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true -o dist
```

Çalıştırılabilir dosya `dist/StreamFit.exe` olarak oluşur. Arayüz metinleri `src/StreamFit/Core/Strings.cs` içindedir (İngilizce ve Türkçe).

## Lisans

MIT, bkz. [LICENSE](LICENSE). Telif hakkı 2026 Wiramus.
