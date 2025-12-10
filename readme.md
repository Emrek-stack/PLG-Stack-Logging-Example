## .NET + Observability Sandbox

.NET web uygulaması için log, metric ve trace trafiğini toplayıp Grafana ile gözlemlemek için hazırlanmış docker-compose senaryosu.

### Gereksinimler
- Docker & Docker Compose
- 2 GB+ boş RAM (stress endpoint'leri RAM/CPU tüketir)

### Hızlı Başlangıç
```bash
docker-compose up -d --build
docker-compose ps   # container'ların ayağa kalktığını doğrula
```

### Trafik Üret ve Gözlemle
- **Log üretimi:** `http://localhost:5000/`
- **CPU stresi:** `http://localhost:5000/cpu-stress`
- **RAM stresi:** `http://localhost:5000/memory-stress` (birkaç kez tetikle)
- **Deadlock testi:** `http://localhost:5000/deadlock` (istek takılı kalır)

### Grafana Kurulumu
1) `http://localhost:3000` (kullanıcı/parola: `admin`/`admin`)
2) `Connections > Data Sources` üzerinden ekle:
   - **Prometheus** → URL: `http://prometheus:9090` → **Save & Test**
   - **Loki** → URL: `http://loki:3100` → **Save & Test**

### Faydalı İpuçları
- Logları Loki'de incelemek için Grafana'da **Explore > Loki** seç, `{{service_name="app"}}` benzeri label filtreleri kullan.
- CPU/Mem endpoint'lerini arka arkaya tetikleyerek Prometheus'ta anlık metric yükselişlerini izle.
- Container loglarını hızlıca görmek için: `docker-compose logs -f app api gateway` (servis adlarını kendi compose içeriğine göre güncelle).
