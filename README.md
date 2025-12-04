# Book Rating Engine API

ASP.NET Core Web API (.NET 8) za ocjenjivanje knjiga, korisničke naloge i upravljanje sadržajem. Projekat koristi Docker i SQL Server bazu.

##  Pokretanje aplikacije

### Preduslov

- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Pokretanje preko Dockera

1. Otvorite terminal u root folderu projekta (gdje se nalazi `docker-compose.yml`)
2. Pokrenite:

   ```bash
   docker-compose up --build

3. Kada se kontejneri pokrenu, otvorite browser:

      http://localhost:5001

  *Bićete automatski preusmjereni na Swagger UI za testiranje API-ja.


4. Svi endpointi su dostupni putem Swaggera:
     http://localhost:5001/swagger/index.htm