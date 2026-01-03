create database School
use school
create table Student
(
Id INT PRIMARY KEY,
[Name] NVARCHAR(50),
[Description] NVARCHAR(50),
Age INT
);
SELECT * FROM Student