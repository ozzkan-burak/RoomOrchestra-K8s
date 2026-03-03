# RoomOrchestra-K8s# StaySync

**StaySync**, yüksek ölçekli ve tutarlılık odaklı bir konaklama rezervasyon sistemidir. .NET, React/Next.js ve Kubernetes ekosistemi üzerine inşa edilmiş uçtan uca bir mikroservis mimarisidir.

## Mimari Özellikler

- **Backend:** .NET 8/9 Web API (Clean Architecture)
- **Frontend:** Next.js 14/15 (App Router) & Tailwind CSS
- **Orchestration:** Kubernetes (K8s) & Helm Charts
- **Messaging:** Apache Kafka / RabbitMQ (Outbox Pattern)
- **Consistency:** Distributed Locking with Redis (Redlock)
- **API Gateway:** Ocelot veya YARP
- **Persistence:** PostgreSQL (Transactional Data) & Redis (Caching)

## 🛠 Teknik Derinlik (The "Deep Detail")

Sistem, rezervasyon çakışmalarını önlemek için **Strong Consistency** modelini benimser. Dağıtık sistemlerdeki "Race Condition" problemlerini çözmek adına Redis tabanlı **Distributed Locking** mekanizması entegre edilmiştir.

## 🏗 Klasör Yapısı (Taslak)

/src
/services
/Booking.Service
/Inventory.Service
/Payment.Service
/gateways
/ApiGateway
/web-apps
/stay-sync-client
/deployments
/k8s
/docker-compose
