echo ----------------------------------------------------
echo "###### expect 'bad reqeust.'"
curl http://localhost:8002/flashcard
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'bad reqeust.'"JSON result for flashcard. subject: Geography, Question: what is the capital of Brazil?
curl "http://localhost:8002/flashcard?id=10"
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Flashcard created successfully'"
curl --header "Content-Type: application/json" --request POST -d '{"subject":"cURL Test","question":"q","questionType":"text","answer":"a","answerType":"text","tags":"cURL, Test","owner":"1"}'  http://localhost:8002/flashcard
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Flashcard updated successfully'"
curl --header "Content-Type: application/json" --request PUT -d '{"id":"35", "subject":"cURL Test","question":"q","questionType":"text","answer":"a","answerType":"text","tags":"cURL, Test","owner":"1"}'  http://localhost:8002/flashcard
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Deleteion Completed'"
curl --header "Content-Type: application/json" --request DELETE http://localhost:8002/flashcard/?id=35
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Flashcard created successfully'"
curl --header "Content-Type: application/json" --request POST -d '{"subject":"cURL Test","question":"q","questionType":"text","answer":"a","answerType":"text","tags":"cURL, Test","owner":"1"}'  http://localhost:8002/flashcard
echo
echo ----------------------------------------------------
echo
echo
echo ----------------------------------------------------
echo "###### expect 'Deleteion Completed'"
curl --header "Content-Type: application/json" --request DELETE http://localhost:8002/flashcard/?subject=cURL%20Test
echo
echo ----------------------------------------------------
