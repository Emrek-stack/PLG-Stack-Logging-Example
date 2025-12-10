Nasıl Çalıştıracaksın?
Dosyaları yukarıdaki yapıda oluştur.

Terminalden projenin ana dizininde şu komutu çalıştır:

Bash

docker-compose up -d --build
Container'ların ayağa kalkmasını bekle (docker-compose ps ile kontrol et).

Test ve Gözlem Senaryosu
1. Trafik Yarat: Tarayıcından veya Postman'den şu adreslere git:

http://localhost:5000/ (Log üretir)

http://localhost:5000/cpu-stress (CPU metriğini zıplatır)

http://localhost:5000/memory-stress (Birkaç kez bas, RAM kullanımını artır)

http://localhost:5000/deadlock (Sayfa dönmeyecek, kilitlenecek)

2. Grafana Kurulumu:

http://localhost:3000 adresine git (User: admin, Pass: admin).

Connections > Data Sources menüsüne git.

Add Data Source -> Prometheus:

URL: http://prometheus:9090

"Save & Test" de.

Add Data Source -> Loki:

URL: http://loki:3100

"Save & Test" de.