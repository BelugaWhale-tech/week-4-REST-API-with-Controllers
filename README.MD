## terminal kommando

Disse to kommandoene kan gjøres i terminalen mens api'et kjører og vil legge til ett objekt hver.

curl.exe -i -X POST "http://localhost:5049/api/todo" -H "Content-Type: application/json" -H "Accept: application/json" -d '{"Title":"Title","Description":""}' 

curl.exe -i -X POST "http://localhost:5049/api/todo" -H "Content-Type: application/json" -H "Accept: application/json" -d '{"Title":"Les en bok","Description":"Les ett kapittel i kveld"}'

### 
Denne kommandoen vil gi utskrift på alle todo's i terminalen.
curl.exe -i "http://localhost:5049/api/todo"

Med en liten endring kan du hente ut spesefikke todos ved å bruke Id dems. eks : 

curl.exe -i "http://localhost:5049/api/Todo/2"

dette vil skrive ut todo nr 2 i terminalen.




