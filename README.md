# Face Recognition
OpenCVSharp kullanarak yüz tanıma uygulaması. Webcam veya dosya üzerinden alınan görüntülerdeki yüzleri tespit eder.

# Kullanılan Teknolojiler
.NET 10, OpenCVSharp, Windows Forms

# Kurulum
1. **Projeyi klonlayın veya proje dizinine gidin:**
   ```powershell
   git clone https://github.com/skulleven/YMH219-FaceRecognition.git
   cd FaceRecognition
   ```

2. **NuGet paketlerini geri yükleyin:**
   ```powershell
   dotnet restore
   ```

3. **Uygulamayı derleyin ve çalıştırın:**
   ```powershell
   dotnet run
   ```
   Alternatif olarak `FaceRecognition.slnx` dosyasını Visual Studio ile açıp uygulamayı başlatabilirsiniz.

# Temel Özellikler
- Webcam üzerinden gerçek zamanlı yüz tespiti
- Dosya üzerinden yüz tespiti
- Yüz tanıma ve isimleme

# Ekran Görüntüleri
<img width="840" height="543" alt="Ekran görüntüsü 2026-11-30 000110" src="https://github.com/user-attachments/assets/74425afb-bddd-4d31-b467-33bb0b17ce76" />
<img width="846" height="546" alt="Ekran görüntüsü 2026-11-30 000100" src="https://github.com/user-attachments/assets/f367a6d0-22ff-4b7b-959e-f6b17ad2b609" />

# Ekstra Notlar
Test edilen veri seti büyük olmadığından karanlık ortamlarda algılamakta zorlanıyor.

Eğitim verisi burdan alınmıştır [GitHub](https://github.com/RizwanMunawar/Face-recognition-using-opencv-computer-vision-/blob/master/trainingData.yml)
Cascade verisi burdan alınmıştır [GitHub](https://github.com/atkinsonbg/face-detection-using-opencvsharp/blob/main/Data/haarcascade_frontalface_alt.xml)

250541110 Melik Buğra Kara
