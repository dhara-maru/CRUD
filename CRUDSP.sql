create database crud
use crud

CREATE TABLE Students
(
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Age INT NOT NULL CHECK (Age BETWEEN 18 AND 60)
);




CREATE OR ALTER PROCEDURE PR_Student_SelectAll
AS
BEGIN
    SELECT StudentID, Name, Email, Age
    FROM Students 
    ORDER BY Name
END


CREATE PROCEDURE PR_Student_SelectByPK
    @StudentID INT
AS
BEGIN
    SELECT S.StudentID, S.Name, S.Email, S.Age
    FROM Students S
    WHERE S.StudentID = @StudentID;
END


CREATE PROCEDURE PR_Student_Insert
    @Name NVARCHAR(100),
    @Email NVARCHAR(100),
    @Age INT
AS
BEGIN
    INSERT INTO Students(Name, Email, Age)
    VALUES (@Name, @Email, @Age);
END


CREATE PROCEDURE PR_Student_UpdateByPK
    @StudentID INT,
    @Name NVARCHAR(100),
    @Email NVARCHAR(100),
    @Age INT
AS
BEGIN
    UPDATE Students
    SET 
        Name = @Name,
        Email = @Email,
        Age = @Age
    WHERE StudentID = @StudentID;
END


CREATE PROCEDURE PR_Student_DeleteByPK
    @StudentID INT
AS
BEGIN
    DELETE FROM Students
    WHERE StudentID = @StudentID;
END

