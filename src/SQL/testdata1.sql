use flashcards; -- use the right database
-- create test flashcards
insert into
    flashcard
values (
        NULL, "what is the capital of France?", 1, "Paris",  1, "Geography", "Europe,North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of England?",  1, "London",  1, "Geography", "Europe,North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Germany?",  1, "Berlin",  1, "Geography", "Europe, North", 1
    );

insert into
    flashcard
values (
        NULL, "what is the capital of Japan?",  1, "Tokyo",  1, "Geography", "Asia, East", 1
    );

insert into
    flashcard
values (
        NULL, "what is the capital of China?",  1, "Beijing",  1, "Geography", "Asia, East", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Russia?",  1, "Moscow",  1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Spain?",  1, "Madrid",  1, "Geography", "Europe, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Italy?",  1, "Rome",  1, "Geography", "Europe, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of New Zealand?",  1, "Auckland",  1, "Geography", "Oceania", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Brazil?",  1, "Rio de Janeiro",  1, "Geography", "Americas, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Australia?", 1, "Canberra", 1, "Geography", "Oceania", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Thailand?", 1, "Bangkok", 1, "Geography", "Asia, Southeast", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of USA?", 1, "Washington", 1, "Geography", "Americas, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Sweden?", 1, "Stockholm", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Denmark?", 1, "Copenhagen", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Holland?", 1, "Amsterdam", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Belgium?", 1, "Brussels", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Portugal?", 1, "Lisbon", 1, "Geography", "Europe, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Greece?", 1, "Athens", 1, "Geography", "Europe, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Romania?", 1, "Bucharest", 1, "Geography", "Europe, South", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Switzerland?", 1, "Geneva", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of Poland?", 1, "Warsaw", 1, "Geography", "Europe, North", 1
    );
insert into
    flashcard
values (
        NULL, "what is the capital of India?", 1, "New Delhi", 1, "Geography", "Asia", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test1, hovercrafts", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test1, hovercrafts", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test1, hovercrafts", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test1, hovercrafts", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test1, eels", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test2, eels", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test2, eels", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test2, eels", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test2, eels", 1
    );
insert into
    flashcard
values (
        NULL, "w?", 1, "a", 1, "test", "test2, eels", 1
    );
-- create test decks
insert into
    deck
values (
        NULL, "capitals", "capital cities of the world!", 1
    );
insert into
    deck
values (
        NULL, "capitals Europe", "capital cities of europe!", 1
    );
insert into
    deck
values (
        NULL, "test", "deck for tresting with short q and a", 1
    );

-- add cards to decks.
insert into deckEntry values (1, 1);
insert into deckEntry values (1, 2);
insert into deckEntry values (1, 3);
insert into deckEntry values (1, 4);
insert into deckEntry values (1, 5);
insert into deckEntry values (1, 6);
insert into deckEntry values (1, 7);
insert into deckEntry values (1, 8);
insert into deckEntry values (1, 9);
insert into deckEntry values (1, 10);
insert into deckEntry values (1, 11);
insert into deckEntry values (1, 12);
insert into deckEntry values (1, 13);
insert into deckEntry values (1, 14);
insert into deckEntry values (1, 15);
insert into deckEntry values (1, 16);
insert into deckEntry values (1, 17);
insert into deckEntry values (1, 18);
insert into deckEntry values (1, 19);
insert into deckEntry values (1, 20);
insert into deckEntry values (1, 21);
insert into deckEntry values (1, 22);
insert into deckEntry values (1, 23);
insert into deckEntry values (2, 24);
insert into deckEntry values (2, 25);
insert into deckEntry values (2, 26);
insert into deckEntry values (2, 27);
insert into deckEntry values (2, 28);
insert into deckEntry values (2, 29);
insert into deckEntry values (3, 30);
insert into deckEntry values (3, 31);
insert into deckEntry values (3, 32);
insert into deckEntry values (3, 33);

-- select examples
select *
from flashcard -- select all columns from flashcard
;

-- select cardIds for specific named deck, joing deck to deck Entry
select cardId
from deckEntry, deck
where
    deck.name = "capitals Europe"
    and deck.id = deckEntry.deckId -- join deck to deckEntry
;

-- select flashcard columns for specific named deck, joining deck and flashcard to deckEntry
select question, answer, subject
from deckEntry de, deck d, flashcard f
where
    d.name = "capitals Europe"
    and d.id = de.deckId -- join deck to deckEntry
    and f.id = de.cardId -- join flashcard to deckEntry
;

INSERT INTO `deckEntry` VALUES (
    (SELECT id FROM Deck WHERE name='capitals'), 24)
