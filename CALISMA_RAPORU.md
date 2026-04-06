# CALISMA RAPORU - Akilli Depo Yonetim Sistemi

## 1. Proje Ozeti

Akilli Depo Yonetim Sistemi, endustriyel ve elektronik parcalarin depo icerisinde takibini saglayan full-stack bir web uygulamasidir. Sistem; urun tanimlama, depoya giris (stok ekleme), depodan cikis (stok azaltma) islemlerini desteklemektedir.

### Temel Ozellikler
- Urun CRUD islemleri (ekleme, listeleme, guncelleme, silme)
- Stok giris/cikis hareketleri takibi
- Depo ve raf yonetimi
- Dashboard ozet kartlari ile anlik stok durumu
- Server-side pagination, arama ve filtreleme
- Multi-tenant yapi (CompanyId bazli veri izolasyonu)
- Soft delete ile guvenli silme

## 2. Kullanilan Teknolojiler ve Versiyonlari

| Katman | Teknoloji | Versiyon |
|--------|-----------|----------|
| Backend | .NET (ASP.NET Core Web API) | 9.0 |
| Frontend | React + TypeScript | 18.x |
| UI Framework | Material-UI (MUI) | 5.x |
| Veritabani | MS SQL Server (Azure SQL Edge) | 2022 |
| ORM | Entity Framework Core | 9.0.0 |
| HTTP Client | Axios | 1.x |
| Container | Docker Desktop | Latest |
| IDE | Visual Studio Code | Latest |
| API Dokumantasyonu | Swashbuckle (Swagger) | 6.5.0 |

## 3. Mimari Yapi

Proje katmanli mimari yaklasimi ile gelistirilmistir:

Controller -> Manager -> Repository -> Entity (DbContext)


### Katmanlar
- **AkilliDepo.Entities**: Veritabani modelleri, DbContext, DTO siniflari
- **AkilliDepo.Repositories**: Veritabani islemlerini gerceklestiren katman (EF Core ile)
- **AkilliDepo.Managers**: Is mantigi ve validasyonlarin yer aldigi katman
- **AkilliDepo.API**: HTTP endpoint'lerinin tanimlandigi katman

### Entity Tasarimi
- **Warehouse**: Depo bilgileri (ad, konum, aciklama, aktiflik durumu)
- **Shelf**: Raf bilgileri (kod, bolge, kapasite, depo iliskisi)
- **Product**: Urun bilgileri (ad, SKU, kategori, marka, fiyat, stok, raf iliskisi)
- **StockMovement**: Stok hareketleri (urun, hareket tipi, miktar, referans no)

### Veritabani Iliskileri
- Warehouse 1:N Shelf (Bir depoda birden fazla raf)
- Shelf 1:N Product (Bir rafta birden fazla urun)
- Product 1:N StockMovement (Bir urunun birden fazla stok hareketi)

## 4. Zorunlu Teknik Gereksinimler Uyumu

| Gereksinim | Durum | Aciklama |
|-----------|-------|----------|
| Her entity'de CompanyId (multi-tenant) | Uygulandı | BaseEntity'de tanimli |
| Soft delete (IsDeleted) | Uygulandı | BaseEntity + Global Query Filter |
| Server-side pagination | Uygulandı | Product ve StockMovement listelerinde |
| EF Core Migration ile DB olusturma | Uygulandı | InitialCreate migration |
| HTTP PUT/DELETE kullanilmamasi | Uygulandı | Sadece GET ve POST kullanildi |
| EntityState.Modified kullanimi | Uygulandı | GenericRepository.UpdateAsync |
| Raw SQL kullanilmamasi | Uygulandı | Tum islemler EF Core LINQ ile |
| CompanyId bazli filtreleme | Uygulandı | Tum endpoint'lerde kontrol |
| Frontend tek sayfa (SPA) | Uygulandı | React SPA - DashboardPage |
| Ozet bilgi kartlari | Uygulandı | 5 adet dashboard karti |
| Sayfalanmis tablo | Uygulandı | Server-side pagination (varsayilan 25) |
| Ekleme/duzenleme modali | Uygulandı | MUI Dialog |
| Silme onay modali | Uygulandı | MUI Dialog ile onay |
| PascalCase (Backend) | Uygulandı | Tum C# kodlarinda |
| camelCase (Frontend) | Uygulandı | Tum TypeScript kodlarinda |
| Request Body PascalCase | Uygulandı | Frontend'den PascalCase gonderiliyor |

## 5. API Endpoint'leri

### Product Controller
- GET /api/Product/{id}?companyId=X - Urun detay
- GET /api/Product/list?CompanyId=X&Page=1&PageSize=25&Search=&Category= - Sayfalanmis liste
- GET /api/Product/dashboard-stats?companyId=X - Dashboard istatistikleri
- POST /api/Product/create - Urun olustur
- POST /api/Product/update - Urun guncelle
- POST /api/Product/delete - Urun sil (soft delete)

### StockMovement Controller
- GET /api/StockMovement/list?CompanyId=X&Page=1&PageSize=25 - Hareket listesi
- POST /api/StockMovement/create - Yeni stok hareketi

### Warehouse Controller
- GET /api/Warehouse/by-company/{companyId} - Depo listesi
- POST /api/Warehouse/create - Depo olustur
- POST /api/Warehouse/update - Depo guncelle
- POST /api/Warehouse/delete - Depo sil

### Shelf Controller
- GET /api/Shelf/by-company/{companyId} - Raf listesi
- GET /api/Shelf/by-warehouse/{warehouseId}?companyId=X - Depoya gore raflar
- POST /api/Shelf/create - Raf olustur
- POST /api/Shelf/update - Raf guncelle
- POST /api/Shelf/delete - Raf sil

## 6. Karsilasilan Sorunlar ve Cozumler

### 1. Apple Silicon (M1/M2) SQL Server Uyumlulugu
- **Sorun**: MS SQL Server resmi Docker image'i ARM64 desteklemiyor
- **Cozum**: Azure SQL Edge kullanildi (native ARM64 destegi var)

### 2. EF Core Migration Tool PATH Sorunu
- **Sorun**: dotnet-ef komutu terminalde bulunamadi
- **Cozum**: export PATH ile .dotnet/tools dizini PATH'e eklendi

### 3. MUI Grid v2 API Degisikligi
- **Sorun**: MUI'da Grid item prop'u ve xs/sm/md prop'lari degisti
- **Cozum**: size={{ xs: 12, sm: 6, md: 2.4 }} yeni syntax'i kullanildi

### 4. Swagger Paketi Eksikligi
- **Sorun**: .NET 9.0'da Swashbuckle varsayilan olarak gelmiyor
- **Cozum**: Swashbuckle.AspNetCore NuGet paketi manuel eklendi

### 5. Docker Desktop Kapanma Sorunu
- **Sorun**: Docker Desktop kapandiginda SQL Server container'i duruyor
- **Cozum**: --restart unless-stopped parametresi ile container olusturuldu

### 6. PascalCase/camelCase Uyumu
- **Sorun**: Backend PascalCase doner, frontend camelCase bekler
- **Cozum**: PropertyNamingPolicy = null ile PascalCase korundu, frontend'de mapping yapildi

## 7. Mimari Kararlar ve Nedenleri

### Generic Repository Pattern
Tekrar eden CRUD islemlerini tek bir yerde toplamak icin GenericRepository kullanildi. BaseEntity uzerinden calisan generic yapiyla kod tekrari onlendi.

### Global Query Filter (Soft Delete)
Soft delete kontrolunu her sorguda manuel yapmak yerine DbContext'te HasQueryFilter kullanilarak otomatik filtreleme saglandi. IsDeleted=true olan kayitlar otomatik olarak sonuclardan haric tutulur.

### DTO Pattern
Entity'ler dogrudan API'den donmek yerine DTO siniflari kullanildi. Bu sayede gereksiz veri transferi onlendi, navigation property'lerden kaynaklanan dongusel referans sorunlari engellendi.

### Server-Side Pagination
Buyuk veri setlerinde performans icin tum veriler frontend'e gonderilmek yerine Skip/Take ile sadece gerekli sayfa verisi gonderildi. Varsayilan sayfa boyutu 25 kayit olarak belirlendi.

### Multi-Tenant Yapi
Her entity'de CompanyId alani bulunmakta ve tum sorgularda CompanyId bazli filtreleme yapilmaktadir. CompanyId eksikse BadRequest(400), uyusmuyorsa Forbid(403) donulmektedir.

## 8. Yapay Zeka Kullanimi

Bu projede yapay zeka araclari asagidaki asamalarda kullanilmistir:

- Proje iskeletinin ve katmanli mimarinin olusturulmasinda
- Entity, Repository, Manager ve Controller siniflarinin kodlanmasinda
- React frontend bilesenlerinin MUI ile gelistirilmesinde
- TypeScript tip hatalarinin ve MUI API degisikliklerinin cozumunde
- Docker ve veritabani konfigurasyonunda
- Bu raporun yapilandirilmasinda

Tum kullanilan teknolojiler, framework'ler ve yontemler hakkinda bilgi sahibi olunmaktadir. Yapay zeka uretkenlik araci olarak kullanilmis, uretilen tum kodlar incelenerek projeye dahil edilmistir.
