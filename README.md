# Face Recognition
OpenCVSharp kullanarak yüz tanıma uygulaması. Webcam veya dosya üzerinden alınan görüntülerdeki yüzleri tespit eder.

# Kullanılan Teknolojiler
.NET 10, OpenCVSharp, Windows Forms

# Kurulum
1. **Projeyi klonlayın veya proje dizinine gidin:**
   ```powershell
   git clone <repo-url>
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
   Alternatif olarak `SpeachApp.slnx` dosyasını Visual Studio ile açıp uygulamayı başlatabilirsiniz.

# Temel Özellikler
- Webcam üzerinden gerçek zamanlı yüz tespiti
- Dosya üzerinden yüz tespiti
- Yüz tanıma ve isimleme

# Ekran Görüntüleri

# Ekstra Notlar
Test edilen veri seti büyük olmadığından karanlık ortamlarda algılamakta zorlanıyor.

Eğitim verisi burdan alınmıştır [GitHub](https://github.com/RizwanMunawar/Face-recognition-using-opencv-computer-vision-/blob/master/trainingData.yml)
Cascade verisi burdan alınmıştır [GitHub](https://github.com/atkinsonbg/face-detection-using-opencvsharp/blob/main/Data/haarcascade_frontalface_alt.xml)

250541110 Melik Buğra Kara