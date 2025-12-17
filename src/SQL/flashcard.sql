-- Active: 1700683127251@@127.0.0.1@3306@flashcards
-- if database exists already, drop it to ensure no errors during script
-- execution and to ensure a clean database build.
DROP DATABASE IF EXISTS flashcards;

CREATE DATABASE flashcards;

use flashcards;

CREATE TABLE user (
    id int NOT NULL AUTO_INCREMENT,
    username VARCHAR(64),
    pword VARCHAR(32),
    PRIMARY KEY (id)
);

INSERT INTO
    user
VALUES
    (NULL, 'admin', '');

INSERT INTO
    user
VALUES
    (NULL, 'daniel',' ');

INSERT INTO
    user
VALUES
    (NULL, 'andrew', '');

CREATE TABLE mediaType (
    id int NOT NULL AUTO_INCREMENT,
    media_type VARCHAR(12) NOT NULL,
    PRIMARY KEY (id)
);

INSERT INTO
    mediaType
VALUES
    (NULL, "text");

INSERT INTO
    mediaType
VALUES
    (NULL, "image");

INSERT INTO
    mediaType
VALUES
    (NULL, "video");

CREATE TABLE flashcard (
    id int NOT NULL AUTO_INCREMENT,
    question VARCHAR(512) NOT NULL,
    question_type int REFERENCES mediaType(id),
    answer VARCHAR(512) NOT NULL,
    answer_type int REFERENCES mediaType(id),
    subject VARCHAR(64) NOT NULL,
    tags VARCHAR(256),
    owner INT NOT NULL REFERENCES user(id),
    PRIMARY KEY (id)
);

CREATE TABLE deck (
    id int NOT NULL AUTO_INCREMENT,
    name varchar(128) NOT NULL,
    description varchar(256),
    owner INT NOT NULL REFERENCES user(id),
    PRIMARY KEY (id)
);

CREATE TABLE deckEntry (
    deckId int NOT NULL REFERENCES deck (id),
    cardId int NOT NULL REFERENCES flashcard (id)
);

CREATE TABLE session (
    id int NOT NULL AUTO_INCREMENT,
    deckName VARCHAR(64) NOT NULL,
    owner int NOT NULL REFERENCES user (id),
    json VARCHAR(2048),
    lastStudied DATETIME,
    PRIMARY KEY (id)
);
