# Yakala

Ekrana fırlatılan hedefleri yere düşmeden fareyle vurduğun bir Unity refleks oyunu. Hedefler farklı konumlardan, rastgele hız ve dönüşle yükselir. Başlangıçta seçtiğin zorluk, iki hedefin çıkışı arasındaki süreyi belirler.

## Nasıl oynanır?

- Bir zorluk seç ve havadaki hedefe tıkla. Her hedef kendi puan değerini skora ekler.
- Normal bir hedefi kaçırırsan tur biter. Kötü hedeflerin düşmesine izin verebilirsin.
- Tur sonunda **Restart** ile aynı sahnede tekrar başlayabilirsin.

## Unity’de açma

1. `git clone https://github.com/mangaltepe/Yakala.git` komutuyla depoyu indir.
2. Unity Hub’da **Add → Add project from disk** ile proje klasörünü seç ve **6000.0.46f1** sürümüyle aç.
3. Project penceresinde `Assets/Scenes/Prototype 5.unity` sahnesini açıp **Play** düğmesine bas.

Hedeflerin hareketi ve tıklama davranışı [Target.cs](Assets/Course%20Library/Sprite/Target.cs) içinde. Hedef üretimi, puan ve yeniden başlatma akışını [GameManager.cs](Assets/Course%20Library/Sprite/GameManager.cs) yönetiyor.
