## terminal kommando

denne kommandoen vil ikke legge til ett objekt da description er tom. det vil gi en feilmelding. (400 bad request)

curl.exe -i -X POST "http://localhost:5049/api/todo" -H "Content-Type: application/json" -H "Accept: application/json" -d '{"Title":"Title","Description":""}' 

denne kommandoen vil legge til ett objekt. 

curl.exe -i -X POST "http://localhost:5049/api/todo" -H "Content-Type: application/json" -H "Accept: application/json" -d '{"Title":"Les en bok","Description":"Les ett kapittel i kveld"}'

### 
Denne kommandoen vil gi utskrift på alle todo's i terminalen.
curl.exe -i "http://localhost:5049/api/todo"

Med en liten endring kan du hente ut spesefikke todos ved å bruke Id dems. eks : 

curl.exe -i "http://localhost:5049/api/Todo/2"

dette vil skrive ut todo nr 2 i terminalen.

### Statuskoder

GET /api/todo --> 200 ok når lista returneres

GET /api/todo/{todoId} 200 ok når oppgaven finnes, eller 404 not found når id ikke finnes. Id settes ikke av bruker men tilegnes ved opprettelse av todo.

POST /api/todo --> 201 Created når oppgavens opprettes. responsen innholder oppgaven og en location

POST /api/todo --> 400 bad request når validering avviser input, for eksempel tom description. 




