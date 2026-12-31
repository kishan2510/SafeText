CREATE DATABASE SafeText;
USE SafeText;

CREATE TABLE UserAuth
(
Id Bigint IDENTITY(100,1) PRIMARY KEY,
Name NVARCHAR(100) NOT NULL,
UserName NVARCHAR(100) UNIQUE NOT NULL,
PassWord NVARCHAR(50),
IsDeleted BIT,
CreatedOn DATETIME NOT NULL,
ModifiedOn DATETIME 
)

CREATE TABLE NotesData
(
Id Bigint,
UserName NVARCHAR(100),
NotesCount NUMERIC,
IsDeleted BIT,
CreatedOn DATETIME NOT NULL,
ModifiedOn DATETIME 
)

CREATE TABLE NotesDatadtl
(
NotesId Int IDENTITY,
UserName NVARCHAR(100),
NotesName NVARCHAR(50),
Notes NVARCHAR(MAX),
IsDeleted BIT,
CreatedOn DATETIME NOT NULL,
ModifiedOn DATETIME 
)

Select * from UserAuth

Select * from NotesData

Select * from NotesDatadtl

INSERT INTO UserAuth (Name, UserName, PassWord, IsDeleted, CreatedOn, ModifiedOn)
VALUES 
('Amit Kumar', 'amitk', 'Amit@123', 0, '2024-12-24 10:00:00', NULL),
('Priya Singh', 'priyasingh', 'Priya@456', 0, '2024-12-23 09:30:00', NULL),
('Ravi Gupta', 'ravig', 'Ravi@789', 0, '2024-12-22 15:45:00', NULL),
('Sneha Verma', 'snehav', 'Sneha@321', 0, '2024-12-21 11:15:00', NULL),
('Rahul Mehta', 'rahulmehta', 'Rahul@101', 0, '2024-12-20 18:00:00', NULL);


INSERT INTO NotesData (Id, UserName, NotesCount, IsDeleted, CreatedOn, ModifiedOn)
VALUES 
(1001, 'amitk', 0, 0, '2024-12-24 10:00:00', NULL),
(1002, 'priyasingh', 0, 0, '2024-12-23 09:30:00', NULL),
(1003, 'ravig', 0, 0, '2024-12-22 15:45:00', NULL),
(1004, 'snehav', 0, 0, '2024-12-21 11:15:00', NULL),
(1005, 'rahulmehta', 0, 0, '2024-12-20 18:00:00', NULL);


INSERT INTO NotesDatadtl (UserName, NotesName, Notes, IsDeleted, CreatedOn, ModifiedOn)
VALUES 
('amitk', 'Work Notes', 'This is a note about project work. Includes tasks and deadlines.', 0, '2024-12-24 10:00:00', NULL),
('amitk', 'Meeting Notes', 'This note contains points discussed in the team meeting held on 23rd December.', 0, '2024-12-24 10:30:00', NULL),
('priyasingh', 'Personal Notes', 'List of personal tasks and reminders for the week.', 0, '2024-12-23 09:30:00', NULL),
('ravig', 'Research Notes', 'Detailed research notes on AI and Machine Learning for the final exam.', 0, '2024-12-22 15:45:00', NULL),
('snehav', 'Event Notes', 'Important points for the upcoming event planning.', 0, '2024-12-21 11:15:00', NULL),
('rahulmehta', 'Study Notes', 'Preparation for competitive exams with notes on various topics.', 0, '2024-12-20 18:00:00', NULL),
('rahulmehta', 'Work Notes', 'Notes on current work progress, including client feedback.', 0, '2024-12-20 18:30:00', NULL);
