# Todo List REST API - Technical Test Backend Intern

REST API untuk mengelola daftar tugas (Todo List). Proyek ini dibuat dengan ASP .NET Core Web API dan menggunakan SQLite sebagai database.

---

### Versi .NET yang Digunakan

- **Framework:** .NET 8
- **SDK Version:** 8.0.418
- **Database:** SQLite
- **ORM:** Entity Framework Core 8.0.0

---

### Cara Setup Database (Migration)

Proyek ini menggunakan Entity Framework Core. Untuk membuat file database (`todo.db`) beserta tabelnya, ikuti langkah-langkah berikut:

1. Buka terminal atau command prompt.
2. Arahkan direktori ke dalam folder proyek utama bernama `TodoListApi`.
3. Jika belum memiliki EF Core CLI tools terinstal, jalankan perintah berikut: `dotnet tool install --global dotnet-ef --version 8.*` (Pastikan menginstal EF Core CLI tools dengan versi 8 agar kompatibel dengan .NET 8)
4. Jalankan perintah berikut untuk men-generate database: `dotnet ef database update`.

_Jika berhasil, file todo.db akan secara otomatis terbuat di dalam folder utama proyek_

---

### Cara Menjalankan Proyek

Anda dapat menjalankan proyek dengan cara berikut:

1. Buka terminal atau command prompt.
2. Pastikan direktori masih berada di dalam folder proyek utama (`TodoListApi`).
3. Jalankan perintah berikut untuk menjalankan proyek: `dotnet run`.
4. Jika berhasil, perintah tersebut akan menghasilkan output berupa URL port yang digunakan (biasanya `http://localhost:5xxx` atau `http://localhost:7xxx`).
5. Salin URL tersebut dan buka browser untuk mengakses Swagger UI untuk melihat dokumentasi API dan melakukan testing secara langsung dengan menambahkan `/swagger` di akhir URL yang anda salin (contoh URL: `http://localhost:5081/swagger`).
