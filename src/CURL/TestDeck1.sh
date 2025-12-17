echo ----------------------------------------------------
echo "###### expect 
ON of all decks in db. 3 decks, capitals, capitals Eurpose and Test.
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect JSON result for deck. name: capitals, description: capital cities of the world.
curl "http://localhost:8003/flashcard?id=1"
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Deck created successfully'"
curl --header "Content-Type: application/json" --request POST -d '{"name":"new deck","description":"Test deck","owner":"admin"}'  http://localhost:8003/deck
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Flashcard updated successfully'"
curl --header "Content-Type: application/json" --request PUT -d '{"id":"4", "name":"new deck","description":"Test deck","owner":"admin"}'  http://localhost:8003/deck
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'No deck deleted'"
curl --header "Content-Type: application/json" --request DELETE http://localhost:8003/deck/?id=4
echo
echo ----------------------------------------------------
echo
echoecho ----------------------------------------------------
echo "###### expect JSON result for deck. name: capitals, description: capital cities of the world.
curl "http://localhost:8003/flashcard?id=1"
echo
echo ----------------------------------------------------
echo
echo
