## terminal kommando
curl.exe -i -X POST "http://localhost:5049/api/todo" -H "Content-Type: application/json" -H "Accept: application/json" -d '{"Title":"Title","Description":""}'

denne kan postes i terminalen for å opprette en todo, har gjort dette for å teste POST funksjonen.

curl.exe -i "http://localhost:5049/api/todo"

Kjørt i terminalen, dette blir vel en GETALL, kjørt i terminalen og alle gjøremålene som er hardkodet inn blir skrevet ut.


