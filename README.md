# 📅 Toplantı Odası Rezervasyon Sistemi (C# & MS SQL)

Bu proje, kurumsal şirketlerdeki toplantı odalarının verimli yönetilmesini sağlayan, çakışmaları önleyen ve personel bazlı rezervasyon takibi yapan kapsamlı bir masaüstü (WinForms) uygulamasıdır.

## 🚀 Öne Çıkan Özellikler

* **Dinamik Oda Takibi:** Odaların anlık doluluk ve uygunluk durumlarını görselleştirir.
* **Akıllı Rezervasyon Kontrolü:** Aynı oda için aynı zaman dilimine birden fazla kayıt yapılmasını veritabanı seviyesinde ve kod bloklarında (Logic) engeller.
* **Kullanıcı ve Yetki Yönetimi:** Personel bazlı giriş sistemi sayesinde her kullanıcı kendi rezervasyonunu yönetebilir.
* **İlişkisel Veritabanı Mimarisi:** Personel, Odalar ve Rezervasyonlar tabloları arasında Foreign Key (Dış Anahtar) ilişkileri kurularak veri bütünlüğü (Data Integrity) sağlanmıştır.

## 🛠️ Kullanılan Teknolojiler

* **Programlama Dili:** C#
* **Framework:** .NET Framework (Windows Forms)
* **Veritabanı:** MS SQL Server
* **Veri Erişimi:** ADO.NET (CRUD işlemleri, SQL Sorguları)

## ⚙️ Kurulum ve Veritabanı Yapılandırması

Sistemi yerel ortamınızda çalıştırmak için şu adımları izleyebilirsiniz:

1.  Projeyi indirin ve Visual Studio ile açın.
2.  **SQL Server Management Studio (SSMS)** üzerinden yeni bir veritabanı oluşturun.
3.  Proje dizinindeki `Database` klasöründe yer alan `.sql` uzantılı script dosyasını SSMS üzerinde çalıştırarak tablo yapılarını ve örnek verileri yükleyin.
4.  Projedeki bağlantı metnini (Connection String) kendi SQL Server sunucu adınıza göre güncelleyin:
    * `Server=SUNUCU_ADINIZ; Database=Veritabani_Adiniz; Integrated Security=True;`
5.  Projeyi derleyin (Build) ve çalıştırın.

## 🔑 Test Verileri

Sistemi hemen denemek için aşağıdaki örnek verileri kullanabilirsiniz:
* **Örnek Amin :** `admin`      
* **Varsayılan Şifre:** `1234`
